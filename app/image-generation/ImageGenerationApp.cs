return await App.Run(args);

// Determines which clients share an app instance. `UserId` is auto-filled per authenticated
// user (so each user gets their own instance); add more fields to partition further, or
// leave the record empty to have every client share a single instance.
public record SessionIdentity(string UserId);

// Per-client data, auto-mapped from URL query params (e.g. `?name=Alice` -> `Name`).
public record ClientParameters(string Name);

public record ImageAttachment(byte[] Data, string MimeType, string FileName);

public record ChatMessage(
    string Id,
    string Role,
    string Text,
    ImageAttachment? Image,
    string CreatedAt,
    bool IsError = false);

public record HistoryItem(
    string Id,
    string Prompt,
    string Preset,
    ImageAttachment Image,
    string CreatedAt);

public record BrowserImageDropArgs(string FileName, string MimeType, long Size, string DataUrl);

public record BrowserDropStatusArgs(string Status);

public static class BrowserImageDropZoneExtensions
{
    public static void BrowserImageDropZone(
        this UIView view,
        bool disabled,
        Func<BrowserImageDropArgs, Task> onDrop,
        Func<BrowserDropStatusArgs, Task>? onStatus = null,
        string[]? style = null,
        string? key = null,
        [System.Runtime.CompilerServices.CallerFilePath] string file = "",
        [System.Runtime.CompilerServices.CallerLineNumber] int line = 0)
    {
        var onDropId = view.CreateAction<BrowserImageDropArgs>(args => onDrop(args.Value));
        var onStatusId = onStatus == null ? null : view.CreateAction<BrowserDropStatusArgs>(args => onStatus(args.Value));

        view.AddNode(
            "browser-image-drop-zone",
            new Dictionary<string, object?>
            {
                ["disabled"] = disabled,
                ["onDropId"] = onDropId,
                ["onStatusId"] = onStatusId
            },
            style: style,
            key: key,
            file: file,
            line: line);
    }
}

[App]
public class ImageGenerationApp(IApp<SessionIdentity, ClientParameters> app)
{
    private const string RoleUser = "user";
    private const string RoleAssistant = "assistant";
    private const long MaxReferenceUploadBytes = 25 * 1024 * 1024;
    private const int MaxReferenceImageDimension = 1600;
    private const int ReferenceJpegQuality = 82;
    private const int MaxChatMessages = 8;
    private const int MaxHistoryItems = 3;
    private static readonly string[] ReferenceImageAccept = ["image/*"];

    private UI UI { get; } = new(app, new Theme());

    private readonly Reactive<List<ChatMessage>> _messages = new([]);
    private readonly Reactive<List<HistoryItem>> _history = new([]);
    private readonly Reactive<string> _composer = new("");
    private readonly Reactive<ImageAttachment?> _referenceImage = new(null);
    private readonly Reactive<ImageAttachment?> _currentImage = new(null);
    private readonly Reactive<string?> _busyAction = new(null);
    private readonly Reactive<bool> _continueFromLatest = new(true);
    private readonly Reactive<bool> _errorOpen = new(false);
    private readonly Reactive<string> _errorMessage = new("");
    private readonly Reactive<string> _size = new("1024");
    private readonly Reactive<string> _quality = new("auto");
    private readonly Reactive<string> _negativePrompt = new("");
    private readonly Reactive<int> _uploadProgress = new(0);
    private readonly Reactive<string> _viewPreset = new("standard-3q-left");
    private readonly Reactive<string> _angleStrength = new("strong");
    private readonly Reactive<string> _backgroundPreset = new("white");
    private readonly Reactive<string> _customBackground = new("modern showroom, soft natural daylight");
    private readonly Reactive<bool> _preserveProduct = new(true);
    private readonly Reactive<string> _uploadStatus = new("");
    private readonly Reactive<bool> _draggingReference = new(false);
    private readonly Reactive<string> _selectionRegion = new("brush");
    private readonly Reactive<double> _selectionX = new(0);
    private readonly Reactive<double> _selectionY = new(76);
    private readonly Reactive<double> _selectionWidth = new(100);
    private readonly Reactive<double> _selectionHeight = new(24);
    private readonly Reactive<string> _selectionPrompt = new("Remove or fix only the brushed area. Keep the rest of the image unchanged.");
    private readonly Reactive<bool> _useReferenceForSelection = new(true);
    private readonly Reactive<string> _brushTool = new("brush");
    private readonly Reactive<double> _brushWidth = new(28);
    private readonly Reactive<int> _brushSaveTrigger = new(0);
    private readonly Reactive<int> _brushUndoTrigger = new(0);
    private readonly Reactive<int> _brushRedoTrigger = new(0);
    private readonly Reactive<int> _brushResetKey = new(0);
    private readonly Reactive<bool> _brushCanUndo = new(false);
    private readonly Reactive<bool> _brushCanRedo = new(false);
    private readonly ClientReactive<string> _activeTool = new("image-generation");
    private readonly ClientReactive<string> _theme = new(Constants.DarkTheme);

    public async Task Main()
    {
        app.ClientJoinedAsync += async args =>
        {
            if (string.IsNullOrEmpty(args.ClientContext.Theme))
            {
                _theme.Value = Constants.DarkTheme;
                await ClientFunctions.SetThemeAsync(Constants.DarkTheme);
            }
            else
            {
                _theme.Value = args.ClientContext.Theme == Constants.DarkTheme ? Constants.DarkTheme : Constants.LightTheme;
            }
        };

        UI.Root([Page.Default],
            content: view =>
            {
                view.Column(["h-screen w-full overflow-hidden bg-background text-foreground"], content: view =>
                {
                    RenderTopBar(view);

                    view.Row(["flex flex-1 min-h-0 flex-col lg:flex-row"], content: view =>
                    {
                        RenderReferencePanel(view);
                        RenderChatPanel(view);
                        RenderResultPanel(view);
                    });

                    RenderErrorToast(view);
                });
            });
    }

    private void RenderTopBar(UIView view)
    {
        view.Row(["h-14 flex-shrink-0 items-center justify-between border-b border-secondary bg-background px-4"], content: view =>
        {
            view.Row(["items-center gap-3 min-w-0"], content: view =>
            {
                view.Box(["flex h-9 w-9 items-center justify-center rounded-md bg-brand-solid text-primary-on-brand"], content: view =>
                {
                    view.Icon(["h-5 w-5"], name: "wand-sparkles");
                });

                view.Column(["min-w-0 gap-0"], content: view =>
                {
                    view.Text([Text.Body, "font-semibold text-primary truncate"], "Image dashboard");
                    view.Text([Text.Caption, "text-muted-foreground truncate"], "Gemini 2.5 Flash Image");
                });
            });

            view.Row(["items-center gap-2"], content: view =>
            {
                if (_messages.Value.Count > 0 || _currentImage.Value != null || _referenceImage.Value != null)
                {
                    view.Button([Button.GhostMd, Button.Icon, "hover:bg-foreground/10"],
                        label: "Clear",
                        onClick: () =>
                        {
                            _messages.Clear();
                            _currentImage.Value = null;
                            _referenceImage.Value = null;
                            _composer.Value = "";
                        },
                        content: view => view.Icon([Icon.Default], name: "trash-2"));
                }

                view.Button([Button.GhostMd, Button.Icon, "hover:bg-foreground/10"],
                    label: "Theme",
                    onClick: ToggleThemeAsync,
                    content: view => view.Icon([Icon.Default], name: _theme.Value == Constants.DarkTheme ? "sun" : "moon"));
            });
        });
    }

    private void RenderReferencePanel(UIView view)
    {
        view.Column([
            "w-full flex-shrink-0 border-b border-secondary bg-surface lg:h-full lg:w-[430px] lg:border-b-0 lg:border-r"
        ], content: view =>
        {
            view.ScrollArea(
                rootStyle: ["h-full min-h-0"],
                viewportStyle: ["p-4 lg:p-5"],
                content: view =>
                {
                    view.Column(["gap-5"], content: view =>
                    {
                        RenderWorkflowIntro(view);
                        RenderUploadArea(view);
                        RenderReferencePreview(view);
                        RenderPresetControls(view);
                        RenderGenerationSettings(view);
                        RenderSelectedAreaEditor(view);
                        RenderHistoryPanel(view);
                    });
                });
        });
    }

    private void RenderWorkflowIntro(UIView view)
    {
        view.Column(["gap-3 rounded-md border border-brand-secondary bg-brand-primary-alt p-3"], content: view =>
        {
            view.Row(["items-center justify-between gap-3"], content: view =>
            {
                view.Row(["min-w-0 items-center gap-3"], content: view =>
                {
                    view.Box(["flex h-9 w-9 flex-shrink-0 items-center justify-center rounded-md bg-brand-solid text-primary-on-brand"], content: view =>
                    {
                        view.Icon(["h-5 w-5"], name: "wand-sparkles");
                    });

                    view.Column(["min-w-0 gap-0.5"], content: view =>
                    {
                        view.Text([Text.Body, "font-semibold text-primary"], "Product image workflow");
                        view.Text([Text.Caption, "text-muted-foreground"], HasActiveReference() ? BuildReferenceStatusLabel() : "Add a reference or write a prompt");
                    });
                });

                view.Box([
                    "flex h-8 flex-shrink-0 items-center rounded-md px-2.5 text-xs font-medium",
                    HasActiveReference() ? "bg-success-primary text-success-primary" : "bg-warning-primary text-warning-primary"
                ], content: view =>
                {
                    view.Text(text: HasActiveReference() ? "Ready" : "Needs input");
                });
            });

            view.Box(["grid grid-cols-3 gap-2"], content: view =>
            {
                RenderMiniStep(view, "1", "Reference", _referenceImage.Value != null || HasActiveReference());
                RenderMiniStep(view, "2", "Recipe", true);
                RenderMiniStep(view, "3", "Generate", _currentImage.Value != null);
            });
        });
    }

    private static void RenderMiniStep(UIView view, string number, string label, bool active)
    {
        view.Box([
            "rounded-md border px-2 py-2",
            active ? "border-brand-secondary bg-brand-primary text-brand-primary" : "border-secondary bg-background text-muted-foreground"
        ], content: view =>
        {
            view.Row(["items-center gap-2"], content: view =>
            {
                view.Box([
                    "flex h-5 w-5 flex-shrink-0 items-center justify-center rounded-sm text-[11px] font-semibold",
                    active ? "bg-brand-solid text-primary-on-brand" : "bg-muted text-muted-foreground"
                ], content: view => view.Text(text: number));

                view.Text([Text.Caption, "truncate font-medium"], label);
            });
        });
    }

    private static void RenderStepHeader(UIView view, string number, string title, string icon, string? status = null)
    {
        view.Row(["items-center justify-between gap-3"], content: view =>
        {
            view.Row(["min-w-0 items-center gap-2"], content: view =>
            {
                view.Box(["flex h-7 w-7 flex-shrink-0 items-center justify-center rounded-md bg-brand-primary text-brand-primary"], content: view =>
                {
                    view.Icon(["h-4 w-4"], name: icon);
                });

                view.Column(["min-w-0 gap-0"], content: view =>
                {
                    view.Text([Text.Body, "font-semibold text-primary"], $"{number}. {title}");
                    if (!string.IsNullOrWhiteSpace(status))
                    {
                        view.Text([Text.Caption, "truncate text-muted-foreground"], status);
                    }
                });
            });
        });
    }

    private void RenderQuickRecipeButton(UIView view, string title, string detail, string icon, bool active, Action apply)
    {
        view.Button([
            Button.OutlineMd,
            "h-auto min-h-[76px] w-full justify-start border px-3 py-3 text-left hover:bg-brand-primary",
            active ? "border-brand bg-brand-primary text-brand-primary" : "border-secondary bg-background"
        ],
            label: title,
            onClick: () =>
            {
                apply();
            },
            content: view =>
            {
                view.Row(["w-full items-start gap-3"], content: view =>
                {
                    view.Box([
                        "flex h-8 w-8 flex-shrink-0 items-center justify-center rounded-md",
                        active ? "bg-brand-solid text-primary-on-brand" : "bg-muted text-brand-primary"
                    ], content: view => view.Icon(["h-4 w-4"], name: icon));

                    view.Column(["min-w-0 gap-0.5"], content: view =>
                    {
                        view.Text([Text.Caption, "font-semibold text-primary"], title);
                        view.Text([Text.Caption, "whitespace-normal text-muted-foreground"], detail);
                    });
                });
            });
    }

    private void RenderOptionButton(UIView view, string value, string label, string icon, string currentValue, Action<string> setValue)
    {
        var active = currentValue == value;

        view.Button([
            Button.OutlineMd,
            "h-10 justify-start gap-2 px-3",
            active ? "border-brand bg-brand-primary text-brand-primary" : "border-secondary bg-background"
        ],
            label: label,
            onClick: () =>
            {
                setValue(value);
            },
            content: view =>
            {
                view.Icon(["h-4 w-4 flex-shrink-0"], name: icon);
                view.Text([Text.Caption, "truncate font-medium"], label);
            });
    }

    private void RenderUploadArea(UIView view)
    {
        view.Column(["gap-3"], content: view =>
        {
            view.Row(["items-center justify-between gap-3"], content: view =>
            {
                RenderStepHeader(view, "1", "Reference image", "image", BuildReferenceStatusLabel());

                view.ActionButton([Button.GhostMd, Button.Icon, "hover:bg-foreground/10"],
                    action: ActionKind.CaptureImage,
                    label: "Camera",
                    disabled: _busyAction.Value != null,
                    options: new CaptureImageActionOptions
                    {
                        Format = ClientImageCaptureFormat.Jpeg,
                        Quality = 0.92,
                        Width = 1024,
                        Height = 1024
                    },
                    onActionComplete: HandleCameraCaptureAsync,
                    content: view => view.Icon([Icon.Default], name: "camera"));
            });

            view.BrowserImageDropZone(
                disabled: _busyAction.Value != null,
                onDrop: HandleBrowserImageDropAsync,
                onStatus: async args =>
                {
                    _uploadStatus.Value = args.Status;
                },
                style: [
                    FileUpload.Zone.Compact,
                    "min-h-[132px] flex w-full items-center justify-center",
                    "data-[dragging=true]:border-brand data-[dragging=true]:bg-brand-solid/10"
                ]);

            view.FileUpload(
                [Button.OutlineMd, Button.IconLeft, "w-full justify-center"],
                accept: ReferenceImageAccept,
                maxFileSize: MaxReferenceUploadBytes,
                allowPaste: false,
                disabled: _busyAction.Value != null,
                onUploadPreStart: ValidateReferenceUploadAsync,
                onUploadStart: HandleReferenceUploadStartAsync,
                onUploadProgress: HandleReferenceUploadProgressAsync,
                onUploadComplete: HandleReferenceUploadAsync,
                onUploadError: HandleReferenceUploadErrorAsync,
                content: view =>
                {
                    view.Icon([Icon.Default], name: "folder-open");
                    view.Text(text: "Choose reference image");
                });

            if (_uploadProgress.Value is > 0 and < 100)
            {
                view.Column(["gap-1"], content: view =>
                {
                    view.Box(["h-2 overflow-hidden rounded-full bg-muted"], content: view =>
                    {
                        view.Box([$"h-full rounded-full bg-brand-solid w-[{_uploadProgress.Value}%]"]);
                    });

                    view.Text([Text.Caption, "text-muted-foreground"], _uploadStatus.Value);
                });
            }
            else if (!string.IsNullOrWhiteSpace(_uploadStatus.Value))
            {
                view.Row(["items-center gap-2 rounded-md border border-secondary bg-background px-3 py-2"], content: view =>
                {
                    view.Icon(["h-4 w-4 text-brand-primary"], name: _referenceImage.Value == null ? "info" : "check-circle-2");
                    view.Text([Text.Caption, "min-w-0 flex-1 truncate text-muted-foreground"], _uploadStatus.Value);
                });
            }
        });
    }

    private void RenderReferencePreview(UIView view)
    {
        var reference = _referenceImage.Value;

            if (reference == null)
            {
                if (_currentImage.Value != null)
                {
                view.Row(["items-start gap-3 rounded-md border border-secondary bg-background p-3"], content: view =>
                {
                    view.Icon(["mt-0.5 h-4 w-4 text-brand-primary"], name: "layers");
                    view.Column(["min-w-0 flex-1 gap-2"], content: view =>
                    {
                        view.Text([Text.Caption, "font-medium text-primary"], _continueFromLatest.Value ? "Using latest result as source" : "Latest result not used");
                        view.Row(["items-center gap-2"], content: view =>
                        {
                            view.Switch([Switch.Default],
                                isChecked: _continueFromLatest.Value,
                                onCheckedChange: async value =>
                                {
                                    _continueFromLatest.Value = value;
                                });
                            view.Text([Text.Caption, "text-muted-foreground"], "Continue editing latest image");
                        });
                    });
                });
            }

            return;
        }

        view.Column(["gap-3"], content: view =>
        {
            view.Text([Text.Caption, "font-medium text-primary"], "Active source");

            view.Box(["overflow-hidden rounded-md border border-secondary bg-background"], content: view =>
            {
                view.Image(["max-h-[260px] w-full object-contain"], data: reference.Data, mimeType: reference.MimeType, alt: reference.FileName);
            });

            view.Row(["items-center justify-between gap-2"], content: view =>
            {
                view.Text([Text.Caption, "min-w-0 flex-1 truncate text-muted-foreground"], reference.FileName);

                view.Button([Button.OutlineMd, Button.Icon],
                    label: "Remove reference",
                    disabled: _busyAction.Value != null,
                    onClick: () =>
                    {
                        _referenceImage.Value = null;
                    },
                    content: view => view.Icon([Icon.Default], name: "x"));
            });
        });
    }

    private void RenderPresetControls(UIView view)
    {
        view.Column(["gap-4 border-t border-secondary pt-5"], content: view =>
        {
            RenderStepHeader(view, "2", "Output recipe", "sliders-horizontal", BuildPresetLabel());

            view.Column(["gap-2"], content: view =>
            {
                view.Text([Text.Caption, "font-semibold text-primary"], "Quick edits");

                view.Box(["grid grid-cols-2 gap-2"], content: view =>
                {
                    RenderQuickRecipeButton(
                        view,
                        "Catalog 3/4",
                        "Standard sample angle on white",
                        "box",
                        _viewPreset.Value == "standard-3q-left" && _backgroundPreset.Value == "white",
                        () =>
                        {
                            _viewPreset.Value = "standard-3q-left";
                            _backgroundPreset.Value = "white";
                            _preserveProduct.Value = true;
                        });

                    RenderQuickRecipeButton(
                        view,
                        "Same room",
                        "Keep room, set sample angle",
                        "home",
                        _viewPreset.Value == "standard-3q-left" && _backgroundPreset.Value == "same",
                        () =>
                        {
                            _viewPreset.Value = "standard-3q-left";
                            _backgroundPreset.Value = "same";
                            _preserveProduct.Value = true;
                        });

                    RenderQuickRecipeButton(
                        view,
                        "Straight front",
                        "Flat front catalog view",
                        "scan-line",
                        _viewPreset.Value == "front",
                        () =>
                        {
                            _viewPreset.Value = "front";
                            _backgroundPreset.Value = "white";
                            _preserveProduct.Value = true;
                        });

                    RenderQuickRecipeButton(
                        view,
                        "New scene",
                        "Use a custom background",
                        "sparkles",
                        _backgroundPreset.Value == "custom",
                        () =>
                        {
                            _viewPreset.Value = "standard-3q-left";
                            _backgroundPreset.Value = "custom";
                            _preserveProduct.Value = true;
                        });
                });
            });

            view.Column(["gap-2"], content: view =>
            {
                view.Text([Text.Caption, "font-semibold text-primary"], "View");

                view.Box(["grid grid-cols-2 gap-2"], content: view =>
                {
                    RenderOptionButton(view, "standard-3q-left", "Sample 3/4", "box", _viewPreset.Value, value => { _viewPreset.Value = value; });
                    RenderOptionButton(view, "front", "Front", "square", _viewPreset.Value, value => { _viewPreset.Value = value; });
                    RenderOptionButton(view, "keep", "Keep view", "camera", _viewPreset.Value, value => { _viewPreset.Value = value; });
                    RenderOptionButton(view, "angle-left", "Left angle", "rotate-ccw", _viewPreset.Value, value => { _viewPreset.Value = value; });
                    RenderOptionButton(view, "angle-right", "Right angle", "rotate-cw", _viewPreset.Value, value => { _viewPreset.Value = value; });
                    RenderOptionButton(view, "detail", "Close-up", "search", _viewPreset.Value, value => { _viewPreset.Value = value; });
                });
            });

            if (IsAnglePreset(_viewPreset.Value) && _viewPreset.Value != "standard-3q-left")
            {
                view.Select(
                    value: _angleStrength.Value,
                    label: "Angle strength",
                    options:
                    [
                        new SelectOption("soft", "Soft angle"),
                        new SelectOption("strong", "Strong angle"),
                        new SelectOption("deep", "Sample angle")
                    ],
                    triggerStyle: [Input.Default, "w-full justify-between"],
                    onValueChange: async value =>
                    {
                        _angleStrength.Value = value;
                    });
            }

            view.Column(["gap-2"], content: view =>
            {
                view.Text([Text.Caption, "font-semibold text-primary"], "Background");

                view.Box(["grid grid-cols-2 gap-2"], content: view =>
                {
                    RenderOptionButton(view, "white", "White", "square", _backgroundPreset.Value, value => { _backgroundPreset.Value = value; });
                    RenderOptionButton(view, "same", "Same room", "home", _backgroundPreset.Value, value => { _backgroundPreset.Value = value; });
                    RenderOptionButton(view, "custom", "New scene", "image-plus", _backgroundPreset.Value, value => { _backgroundPreset.Value = value; });
                    RenderOptionButton(view, "transparent", "Transparent", "layers", _backgroundPreset.Value, value => { _backgroundPreset.Value = value; });
                });
            });

            if (_backgroundPreset.Value == "custom")
            {
                view.TextField(
                    [Input.Default],
                    label: "Background idea",
                    placeholder: "modern kitchen showroom",
                    value: _customBackground.Value,
                    onValueChange: async value =>
                    {
                        _customBackground.Value = value;
                    });
            }

            view.Row(["items-center justify-between gap-3 rounded-md border border-secondary bg-background px-3 py-2"], content: view =>
            {
                view.Column(["min-w-0 gap-0.5"], content: view =>
                {
                    view.Text([Text.Caption, "font-medium text-primary"], "Product lock");
                    view.Text([Text.Caption, "text-muted-foreground"], "Keep shape and design");
                });

                view.Switch([Switch.Default],
                    isChecked: _preserveProduct.Value,
                    onCheckedChange: async value =>
                    {
                        _preserveProduct.Value = value;
                    });
            });

            view.Box(["rounded-md border border-brand-secondary bg-brand-primary-alt p-3"], content: view =>
            {
                view.Column(["gap-2"], content: view =>
                {
                    view.Row(["items-center gap-2 text-brand-primary"], content: view =>
                    {
                        view.Icon(["h-4 w-4"], name: "check-circle-2");
                        view.Text([Text.Caption, "font-semibold"], "Current recipe");
                    });

                    view.Text([Text.Caption, "text-secondary"], BuildRecipeSummary());
                });
            });

            view.Button([Button.PrimaryMd, Button.IconLeft, "h-12 w-full justify-center text-base"],
                disabled: _busyAction.Value != null || !HasActiveReference(),
                onClick: async () =>
                {
                    await SubmitInstructionAsync("");
                },
                content: view =>
                {
                    if (_busyAction.Value != null) view.Box([Icon.Spinner]);
                    else view.Icon([Icon.Default], name: "sparkles");
                    view.Text(text: _busyAction.Value != null ? "Generating" : "Generate image");
                });
        });
    }

    private void RenderGenerationSettings(UIView view)
    {
        view.Column(["gap-4 border-t border-secondary pt-5"], content: view =>
        {
            RenderStepHeader(view, "3", "Advanced settings", "settings-2", $"{BuildQualityLabel()} quality");

            view.Select(
                value: _size.Value,
                label: "Output size",
                options:
                [
                    new SelectOption("1024", "1024 x 1024"),
                    new SelectOption("768", "768 x 768"),
                    new SelectOption("512", "512 x 512")
                ],
                triggerStyle: [Input.Default, "w-full justify-between"],
                onValueChange: async value =>
                {
                    _size.Value = value;
                });

            view.Select(
                value: _quality.Value,
                label: "Render quality",
                options:
                [
                    new SelectOption("auto", "Auto"),
                    new SelectOption("low", "Low"),
                    new SelectOption("medium", "Medium"),
                    new SelectOption("high", "High")
                ],
                triggerStyle: [Input.Default, "w-full justify-between"],
                onValueChange: async value =>
                {
                    _quality.Value = value;
                });

            view.TextField(
                [Input.Default],
                label: "Avoid in result",
                placeholder: "blur, artifacts, extra fingers",
                value: _negativePrompt.Value,
                onValueChange: async value =>
                {
                    _negativePrompt.Value = value;
                });
        });
    }

    private void RenderSelectedAreaEditor(UIView view)
    {
        view.Column(["gap-4 border-t border-secondary pt-5"], content: view =>
        {
            RenderStepHeader(view, "4", "Brush area edit", "paintbrush", _currentImage.Value == null ? "Generate an image first" : "Paint only the part to change");

            var image = _currentImage.Value;
            if (image == null)
            {
                view.Box(["rounded-md border border-secondary bg-background p-4 text-muted-foreground"], content: view =>
                {
                    view.Row(["items-center gap-3"], content: view =>
                    {
                        view.Icon(["h-5 w-5"], name: "paintbrush");
                        view.Text([Text.Caption], "After generation, paint over the part you want to change.");
                    });
                });
                return;
            }

            view.Box(["overflow-hidden rounded-md border border-secondary bg-background"], content: view =>
            {
                view.ImageEditorCanvas(
                    ["h-[360px] w-full"],
                    src: BuildDataUrl(image),
                    brushWidth: Pct(_brushWidth.Value),
                    brushColor: "#ff00ff",
                    tool: _brushTool.Value,
                    zoom: 1,
                    triggerSave: _brushSaveTrigger.Value,
                    triggerUndo: _brushUndoTrigger.Value,
                    triggerRedo: _brushRedoTrigger.Value,
                    key: $"brush-mask-{image.FileName}-{_brushResetKey.Value}",
                    onSave: SubmitBrushAreaEditAsync,
                    onHistoryChange: async args =>
                    {
                        _brushCanUndo.Value = args.CanUndo;
                        _brushCanRedo.Value = args.CanRedo;
                    });
            });

            view.Row(["items-center gap-2"], content: view =>
            {
                RenderBrushToolButton(view, "brush", "Brush", "paintbrush");
                RenderBrushToolButton(view, "eraser", "Erase", "eraser");

                view.Button([Button.OutlineMd, Button.Icon, "hover:bg-foreground/10"],
                    label: "Undo brush",
                    disabled: !_brushCanUndo.Value,
                    onClick: () =>
                    {
                        _brushUndoTrigger.Value++;
                    },
                    content: view => view.Icon([Icon.Default], name: "undo-2"));

                view.Button([Button.OutlineMd, Button.Icon, "hover:bg-foreground/10"],
                    label: "Redo brush",
                    disabled: !_brushCanRedo.Value,
                    onClick: () =>
                    {
                        _brushRedoTrigger.Value++;
                    },
                    content: view => view.Icon([Icon.Default], name: "redo-2"));

                view.Button([Button.OutlineMd, Button.IconLeft, "ml-auto"],
                    label: "Clear brush mask",
                    onClick: () =>
                    {
                        _brushResetKey.Value++;
                        _brushCanUndo.Value = false;
                        _brushCanRedo.Value = false;
                    },
                    content: view =>
                    {
                        view.Icon([Icon.Default], name: "x");
                        view.Text(text: "Clear");
                    });
            });

            view.Column(["gap-2"], content: view =>
            {
                view.Row(["items-center justify-between gap-2"], content: view =>
                {
                    view.Text([Text.Caption, "font-semibold text-primary"], "Brush size");
                    view.Text([Text.Caption, "font-mono text-muted-foreground"], $"{Pct(_brushWidth.Value)}px");
                });

                view.Slider(
                    [Slider.Default],
                    value: [_brushWidth.Value],
                    min: 8,
                    max: 80,
                    step: 1,
                    onValueChange: async values =>
                    {
                        _brushWidth.Value = values.Count > 0 ? values[0] : _brushWidth.Value;
                    },
                    content: view =>
                    {
                        view.SliderTrack([Slider.Track], content: view =>
                        {
                            view.SliderRange([Slider.Range]);
                        });
                        view.SliderThumb([Slider.Thumb]);
                    });
            });

            view.TextArea(
                [Input.Default, "min-h-[92px] resize-none"],
                label: "Change brushed area",
                placeholder: "Example: remove this decoration, or make these legs match the original sample",
                value: _selectionPrompt.Value,
                rows: 3,
                autoResize: true,
                maxRows: 5,
                onValueChange: async value =>
                {
                    _selectionPrompt.Value = value;
                });

            view.Row(["items-center justify-between gap-3 rounded-md border border-secondary bg-background px-3 py-2"], content: view =>
            {
                view.Column(["min-w-0 gap-0.5"], content: view =>
                {
                    view.Text([Text.Caption, "font-medium text-primary"], "Use original reference");
                    view.Text([Text.Caption, "text-muted-foreground"], _referenceImage.Value == null ? "No uploaded reference active" : _referenceImage.Value.FileName);
                });

                view.Switch([Switch.Default],
                    isChecked: _useReferenceForSelection.Value,
                    onCheckedChange: async value =>
                    {
                        _useReferenceForSelection.Value = value;
                    });
            });

            view.Button([Button.PrimaryMd, Button.IconLeft, "h-12 w-full justify-center"],
                disabled: _busyAction.Value != null || _currentImage.Value == null || string.IsNullOrWhiteSpace(_selectionPrompt.Value),
                onClick: () =>
                {
                    _brushSaveTrigger.Value++;
                },
                content: view =>
                {
                    if (_busyAction.Value != null) view.Box([Icon.Spinner]);
                    else view.Icon([Icon.Default], name: "scan-line");
                    view.Text(text: _busyAction.Value == "Editing brushed area" ? "Editing brushed area" : "Edit brushed area");
                });
        });
    }

    private void RenderBrushToolButton(UIView view, string tool, string label, string icon)
    {
        var active = _brushTool.Value == tool;

        view.Button([
            Button.OutlineMd,
            Button.IconLeft,
            active ? "border-brand bg-brand-primary text-brand-primary" : ""
        ],
            label: label,
            onClick: () =>
            {
                _brushTool.Value = tool;
            },
            content: view =>
            {
                view.Icon([Icon.Default], name: icon);
                view.Text(text: label);
            });
    }

    private void RenderSelectionPresetButton(UIView view, string region, string label, string icon, double x, double y, double width, double height, string prompt)
    {
        var active = _selectionRegion.Value == region;

        view.Button([
            Button.OutlineMd,
            "h-10 justify-start gap-2 px-3",
            active ? "border-brand bg-brand-primary text-brand-primary" : "border-secondary bg-background"
        ],
            label: label,
            onClick: () =>
            {
                _selectionRegion.Value = region;
                _selectionX.Value = x;
                _selectionY.Value = y;
                _selectionWidth.Value = width;
                _selectionHeight.Value = height;
                _selectionPrompt.Value = prompt;
            },
            content: view =>
            {
                view.Icon(["h-4 w-4 flex-shrink-0"], name: icon);
                view.Text([Text.Caption, "truncate font-medium"], label);
            });
    }

    private void RenderSelectionSlider(UIView view, string label, Reactive<double> value, double min, double max)
    {
        view.Column(["gap-1"], content: view =>
        {
            view.Row(["items-center justify-between gap-2"], content: view =>
            {
                view.Text([Text.Caption, "text-muted-foreground"], label);
                view.Text([Text.Caption, "font-mono text-muted-foreground"], $"{Pct(value.Value)}%");
            });

            view.Slider(
                [Slider.Default],
                value: [value.Value],
                min: min,
                max: max,
                step: 1,
                onValueChange: async values =>
                {
                    value.Value = values.Count > 0 ? values[0] : value.Value;
                    ClampSelectionToCanvas();
                    _selectionRegion.Value = "custom";
                },
                content: view =>
                {
                    view.SliderTrack([Slider.Track], content: view =>
                    {
                        view.SliderRange([Slider.Range]);
                    });
                    view.SliderThumb([Slider.Thumb]);
                });
        });
    }

    private void RenderHistoryPanel(UIView view)
    {
        view.Column(["gap-3 border-t border-secondary pt-5"], content: view =>
        {
            view.Row(["items-center justify-between gap-3"], content: view =>
            {
                RenderStepHeader(view, "5", "History", "history", _history.Value.Count == 0 ? "No saved images yet" : $"{_history.Value.Count} saved");

                if (_history.Value.Count > 0)
                {
                    view.Button([Button.GhostSm, Button.Icon, "hover:bg-foreground/10"],
                        label: "Clear history",
                        onClick: () =>
                        {
                            _history.Value = [];
                        },
                        content: view => view.Icon([Icon.Default], name: "trash-2"));
                }
            });

            if (_history.Value.Count == 0)
            {
                view.Box(["flex min-h-[120px] items-center justify-center rounded-md border border-secondary bg-background text-muted-foreground"], content: view =>
                {
                    view.Column(["items-center gap-2"], content: view =>
                    {
                        view.Icon(["h-5 w-5"], name: "history");
                        view.Text([Text.Caption], "No saved images");
                    });
                });
                return;
            }

            view.Column(["gap-2"], content: view =>
            {
                foreach (var item in _history.Value.Take(MaxHistoryItems).ToList())
                {
                    view.Box(["rounded-md border border-secondary bg-background p-2"], content: view =>
                    {
                        view.Row(["gap-3"], content: view =>
                        {
                            view.Image(["h-16 w-16 flex-shrink-0 rounded-sm object-cover"], data: item.Image.Data, mimeType: item.Image.MimeType, alt: item.Image.FileName);

                            view.Column(["min-w-0 flex-1 gap-2"], content: view =>
                            {
                                view.Column(["min-w-0 gap-0.5"], content: view =>
                                {
                                    view.Text([Text.Caption, "truncate font-medium text-primary"], item.Preset);
                                    view.Text([Text.Caption, "truncate text-muted-foreground"], item.Prompt);
                                });

                                view.Row(["items-center gap-1"], content: view =>
                                {
                                    view.Button([Button.GhostSm, Button.Icon, "h-8 w-8 hover:bg-foreground/10"],
                                        label: "Use as reference",
                                        onClick: () =>
                                        {
                                            _referenceImage.Value = item.Image;
                                            _continueFromLatest.Value = false;
                                        },
                                        content: view => view.Icon([Icon.Default], name: "image-plus"));

                                    view.ActionButton([Button.GhostSm, Button.Icon, "h-8 w-8 hover:bg-foreground/10"],
                                        action: ActionKind.DownloadFile,
                                        label: "Download",
                                        options: new DownloadFileActionOptions
                                        {
                                            Data = item.Image.Data,
                                            MimeType = item.Image.MimeType,
                                            Filename = item.Image.FileName
                                        },
                                        content: view => view.Icon([Icon.Default], name: "download"));
                                });
                            });
                        });
                    });
                }
            });
        });
    }

    private void RenderChatPanel(UIView view)
    {
        view.Column(["flex min-h-0 flex-1 bg-background"], content: view =>
        {
            RenderMessageStream(view);
            RenderComposer(view);
        });
    }

    private void RenderMessageStream(UIView view)
    {
        view.ScrollArea(
            autoScroll: true,
            autoScrollKey: $"{_messages.Value.Count}:{_busyAction.Value}",
            rootStyle: ["flex-1 min-h-0"],
            viewportStyle: ["mx-auto w-full max-w-4xl px-4 py-5"],
            content: view =>
            {
                if (_messages.Value.Count == 0)
                {
                    RenderEmptyState(view);
                    return;
                }

                view.Column(["gap-5"], content: view =>
                {
                    foreach (var message in _messages.Value.ToList())
                    {
                        RenderMessage(view, message);
                    }

                    if (_busyAction.Value != null)
                    {
                        RenderPendingMessage(view);
                    }
                });
            });
    }

    private void RenderEmptyState(UIView view)
    {
        view.Column(["min-h-[55vh] items-center justify-center gap-5 text-center"], content: view =>
        {
            view.Box(["flex h-14 w-14 items-center justify-center rounded-md border border-secondary bg-surface text-brand-primary"], content: view =>
            {
                view.Icon(["h-7 w-7"], name: "image");
            });

            view.Column(["max-w-xl gap-2"], content: view =>
            {
                view.Text([Text.H2, "text-primary"], "Start a new image");
                view.Text([Text.Body, "text-muted-foreground"], "Upload a reference or write the first prompt.");
            });

            view.Row(["flex-wrap justify-center gap-2"], content: view =>
            {
                foreach (var prompt in new[]
                         {
                             "Create a clean product photo on white acrylic",
                             "Make this look like a cinematic poster",
                             "Change the background to golden hour"
                         })
                {
                    view.Button([Button.OutlineMd, "max-w-full"],
                        onClick: () =>
                        {
                            _composer.Value = prompt;
                        },
                        content: view => view.Text(text: prompt));
                }
            });
        });
    }

    private void RenderMessage(UIView view, ChatMessage message)
    {
        var isUser = message.Role == RoleUser;

        view.Row([isUser ? "justify-end" : "justify-start"], content: view =>
        {
            view.Column([
                "max-w-[min(760px,100%)] gap-2",
                isUser ? "items-end" : "items-start"
            ], content: view =>
            {
                view.Row(["items-center gap-2"], content: view =>
                {
                    view.Text([Text.Caption, "font-medium text-muted-foreground"], isUser ? "You" : "Image AI");
                    view.Text([Text.Caption, "text-muted-foreground/70"], message.CreatedAt);
                });

                view.Box([
                    "w-full rounded-md px-4 py-3",
                    isUser
                        ? "bg-brand-solid text-primary-on-brand"
                        : message.IsError
                            ? "border border-error bg-error-primary text-error-primary"
                            : "border border-secondary bg-card text-card-foreground"
                ], content: view =>
                {
                    if (!string.IsNullOrWhiteSpace(message.Text))
                    {
                        view.Text([Text.Body, "whitespace-pre-wrap"], message.Text);
                    }

                    if (message.Image != null)
                    {
                        view.Image([
                            "mt-3 max-h-[520px] w-full rounded-md border border-secondary bg-background object-contain",
                            isUser ? "border-white/30" : ""
                        ], data: message.Image.Data, mimeType: message.Image.MimeType, alt: message.Image.FileName);
                    }
                });

                if (message.Image != null)
                {
                    view.Row(["flex-wrap gap-2"], content: view =>
                    {
                        view.Button([Button.GhostMd, Button.IconLeft, "hover:bg-foreground/10"],
                            onClick: () =>
                            {
                                _referenceImage.Value = message.Image;
                                _continueFromLatest.Value = false;
                            },
                            content: view =>
                            {
                                view.Icon([Icon.Default], name: "image-plus");
                                view.Text(text: "Use as reference");
                            });

                        view.ActionButton([Button.GhostMd, Button.IconLeft, "hover:bg-foreground/10"],
                            action: ActionKind.DownloadFile,
                            options: new DownloadFileActionOptions
                            {
                                Data = message.Image.Data,
                                MimeType = message.Image.MimeType,
                                Filename = message.Image.FileName
                            },
                            content: view =>
                            {
                                view.Icon([Icon.Default], name: "download");
                                view.Text(text: "Download");
                            });
                    });
                }
            });
        });
    }

    private void RenderPendingMessage(UIView view)
    {
        view.Row(["justify-start"], content: view =>
        {
            view.Box(["rounded-md border border-secondary bg-card px-4 py-3 text-card-foreground"], content: view =>
            {
                view.Row(["items-center gap-3"], content: view =>
                {
                    view.Box([Icon.Spinner]);
                    view.Text([Text.Body], _busyAction.Value ?? "Working");
                });
            });
        });
    }

    private void RenderComposer(UIView view)
    {
        view.Box(["flex-shrink-0 border-t border-secondary bg-background px-4 py-3"], content: view =>
        {
            view.Column(["mx-auto w-full max-w-4xl gap-3"], content: view =>
            {
                var attachment = _referenceImage.Value;
                if (attachment != null)
                {
                    view.Row(["items-center justify-between gap-3 rounded-md border border-secondary bg-surface px-3 py-2"], content: view =>
                    {
                        view.Row(["min-w-0 items-center gap-3"], content: view =>
                        {
                            view.Image(["h-10 w-10 rounded-sm object-cover"], data: attachment.Data, mimeType: attachment.MimeType, alt: attachment.FileName);
                            view.Text([Text.Caption, "truncate text-muted-foreground"], attachment.FileName);
                        });

                        view.Button([Button.GhostMd, Button.Icon, "hover:bg-foreground/10"],
                            label: "Remove attachment",
                            onClick: () =>
                            {
                                _referenceImage.Value = null;
                            },
                            content: view => view.Icon([Icon.Default], name: "x"));
                    });
                }

                view.Row(["items-end gap-2"], content: view =>
                {
                    var canSend = !string.IsNullOrWhiteSpace(_composer.Value) || HasActiveReference();

                    view.TextArea(
                        [Input.Default, "min-h-[52px] flex-1 resize-none"],
                        placeholder: "Message image dashboard",
                        value: _composer.Value,
                        rows: 2,
                        autoResize: true,
                        maxRows: 5,
                        submitOnEnter: true,
                        clearOnSubmit: false,
                        onValueChange: async value =>
                        {
                            _composer.Value = value;
                        },
                        onSubmit: SubmitInstructionAsync);

                    view.Button([Button.PrimaryMd, Button.Icon, "h-[52px] w-[52px] flex-shrink-0"],
                        label: "Send",
                        disabled: _busyAction.Value != null || !canSend,
                        onClick: async () =>
                        {
                            await SubmitInstructionAsync(_composer.Value);
                        },
                        content: view =>
                        {
                            if (_busyAction.Value != null) view.Box([Icon.Spinner]);
                            else view.Icon([Icon.Default], name: "send");
                        });
                });
            });
        });
    }

    private void RenderResultPanel(UIView view)
    {
        view.Column(["hidden w-[380px] flex-shrink-0 border-l border-secondary bg-surface xl:flex"], content: view =>
        {
            view.ScrollArea(
                rootStyle: ["h-full min-h-0"],
                viewportStyle: ["p-4"],
                content: view =>
                {
                    view.Column(["gap-4"], content: view =>
                    {
                        view.Text([Text.Body, "font-semibold text-primary"], "Latest result");

                        var image = _currentImage.Value;
                        if (image == null)
                        {
                            view.Box(["flex min-h-[420px] items-center justify-center rounded-md border border-secondary bg-background text-muted-foreground"], content: view =>
                            {
                                view.Icon(["h-10 w-10"], name: "image");
                            });
                            return;
                        }

                        view.Box(["overflow-hidden rounded-md border border-secondary bg-background"], content: view =>
                        {
                            view.Image(["max-h-[520px] w-full object-contain"], data: image.Data, mimeType: image.MimeType, alt: image.FileName);
                        });

                        view.Row(["gap-2"], content: view =>
                        {
                            view.ActionButton([Button.PrimaryMd, Button.IconLeft, "flex-1"],
                                action: ActionKind.DownloadFile,
                                options: new DownloadFileActionOptions
                                {
                                    Data = image.Data,
                                    MimeType = image.MimeType,
                                    Filename = image.FileName
                                },
                                content: view =>
                                {
                                    view.Icon([Icon.Default], name: "download");
                                    view.Text(text: "Download");
                                });

                            view.Button([Button.OutlineMd, Button.Icon],
                                label: "Use as reference",
                                onClick: () =>
                                {
                                    _referenceImage.Value = image;
                                    _continueFromLatest.Value = false;
                                },
                                content: view => view.Icon([Icon.Default], name: "image-plus"));
                        });
                    });
                });
        });
    }

    private void RenderErrorToast(UIView view)
    {
        view.Toast(
            open: _errorOpen.Value,
            onOpenChange: async open =>
            {
                _errorOpen.Value = open ?? false;
            },
            durationMs: 6000,
            title: "Something went wrong",
            description: _errorMessage.Value,
            showClose: true,
            toastStyle: [Toast.Base, "border-error"],
            viewportStyle: [Toast.ViewportBottomCenter],
            titleStyle: [Toast.Title, "text-error"],
            descriptionStyle: [Toast.Description],
            closeStyle: [Toast.Close]);
    }

    private async Task ToggleThemeAsync()
    {
        var next = _theme.Value == Constants.DarkTheme ? Constants.LightTheme : Constants.DarkTheme;

        if (await ClientFunctions.SetThemeAsync(next))
        {
            _theme.Value = next;
        }
    }

    private async Task HandleReferenceUploadAsync(FileUploadCompleteArgs args)
    {
        _uploadProgress.Value = 0;
        _draggingReference.Value = false;
        _uploadStatus.Value = $"Processing {args.FileName}";

        if (!IsSupportedReferenceImage(args.MimeType, args.FileName))
        {
            ShowUnsupportedImageError(args.FileName);
            return;
        }

        try
        {
            var bytes = await ReadUploadBytesAsync(args);
            var image = await NormalizeReferenceImageAsync(bytes, args.MimeType, args.FileName);
            _referenceImage.Value = image;
            _continueFromLatest.Value = false;
            _uploadStatus.Value = $"Using {image.FileName} as reference";
            AddChatMessage(new ChatMessage(NewId(), RoleUser, $"Uploaded reference image: {image.FileName}", null, NowLabel()));
        }
        catch (Exception ex)
        {
            _uploadStatus.Value = "";
            ShowError("Upload failed", ex);
        }
    }

    private async Task HandleBrowserImageDropAsync(BrowserImageDropArgs args)
    {
        _uploadProgress.Value = 0;
        _draggingReference.Value = false;
        _uploadStatus.Value = $"Processing dropped image: {args.FileName}";

        if (args.Size > MaxReferenceUploadBytes)
        {
            _uploadStatus.Value = $"Image is too large: {args.FileName}";
            ShowError("Upload failed", $"The image must be {FormatFileSize(MaxReferenceUploadBytes)} or smaller.");
            return;
        }

        if (!IsSupportedReferenceImage(args.MimeType, args.FileName))
        {
            ShowUnsupportedImageError(args.FileName);
            return;
        }

        try
        {
            var dropped = DecodeImageData(args.DataUrl, args.FileName);
            var image = await NormalizeReferenceImageAsync(dropped.Data, dropped.MimeType, args.FileName);
            _referenceImage.Value = image;
            _continueFromLatest.Value = false;
            _uploadStatus.Value = $"Using {image.FileName} as reference";
            AddChatMessage(new ChatMessage(NewId(), RoleUser, $"Dropped reference image: {image.FileName}", null, NowLabel()));
        }
        catch (Exception ex)
        {
            _uploadStatus.Value = $"Drop failed: {ex.Message}";
            ShowError("Drop failed", ex);
        }
    }

    private Task<FileUploadPreStartResult> ValidateReferenceUploadAsync(FileUploadPreStartArgs args)
    {
        _uploadProgress.Value = 0;
        _draggingReference.Value = false;

        if (args.Size > MaxReferenceUploadBytes)
        {
            _uploadStatus.Value = "";
            ShowError("Upload failed", $"The image must be {FormatFileSize(MaxReferenceUploadBytes)} or smaller.");
            return Task.FromResult(new FileUploadPreStartResult(false));
        }

        if (!IsSupportedReferenceImage(args.MimeType, args.FileName))
        {
            _uploadStatus.Value = "";
            ShowUnsupportedImageError(args.FileName);
            return Task.FromResult(new FileUploadPreStartResult(false));
        }

        _uploadStatus.Value = $"Starting upload: {args.FileName}";
        return Task.FromResult(new FileUploadPreStartResult(true));
    }

    private Task<FileUploadStartResult> HandleReferenceUploadStartAsync(FileUploadStartArgs args)
    {
        _uploadProgress.Value = 1;
        _uploadStatus.Value = $"Uploading {args.FileName}";
        return Task.FromResult(new FileUploadStartResult(true));
    }

    private Task HandleReferenceUploadProgressAsync(FileUploadProgressArgs args)
    {
        _uploadProgress.Value = Math.Clamp((int)Math.Round(args.ProgressPercentage), 1, 100);
        _uploadStatus.Value = $"Uploading {args.FileName}";
        return Task.CompletedTask;
    }

    private Task HandleReferenceUploadErrorAsync(FileUploadErrorArgs args)
    {
        _uploadProgress.Value = 0;
        _draggingReference.Value = false;
        _uploadStatus.Value = $"Upload failed: {args.ErrorMessage}";
        ShowError("Upload failed", args.ErrorMessage);
        return Task.CompletedTask;
    }

    private void ShowUnsupportedImageError(string fileName)
    {
        _uploadStatus.Value = $"Unsupported image: {fileName}";
        ShowError("Upload failed", $"Use a JPG, PNG, or WebP image for the reference. {fileName} was not accepted.");
    }

    private static bool IsSupportedReferenceImage(string mimeType, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var supportedExtension = extension is ".jpg" or ".jpeg" or ".png" or ".webp" or ".jfif";
        var supportedMime = mimeType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);
        var genericMime = string.IsNullOrWhiteSpace(mimeType)
                          || mimeType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase);

        return supportedMime || (genericMime && supportedExtension);
    }

    private static string FormatFileSize(long bytes)
    {
        var megabytes = bytes / (1024d * 1024d);
        return $"{megabytes:0.#} MB";
    }

    private static async Task<byte[]> ReadUploadBytesAsync(FileUploadCompleteArgs args)
    {
        if (!string.IsNullOrWhiteSpace(args.LocalTempFilePath) && File.Exists(args.LocalTempFilePath))
        {
            return await File.ReadAllBytesAsync(args.LocalTempFilePath);
        }

        if (!string.IsNullOrWhiteSpace(args.AssetUri))
        {
            if (!AssetUri.TryParse(args.AssetUri, out var assetUri, out var failureReason))
            {
                throw new InvalidOperationException($"The upload asset URI was invalid: {failureReason}");
            }

            return await Asset.Instance.GetBytesAsync(assetUri);
        }

        throw new InvalidOperationException("The uploaded file was not available on the server.");
    }

    private async Task HandleCameraCaptureAsync(ActionEvent result)
    {
        if (result is not ImageCaptureActionEvent img || !img.Success || img.Data == null || img.Mime == null)
        {
            ShowError("Camera capture failed", "No image was returned.");
            return;
        }

        try
        {
            var bytes = Convert.FromBase64String(img.Data);
            _referenceImage.Value = new ImageAttachment(bytes, img.Mime, BuildImageFileName(img.Mime, "camera"));
            _continueFromLatest.Value = false;
        }
        catch (Exception ex)
        {
            ShowError("Camera capture failed", ex);
        }
    }

    private async Task SubmitInstructionAsync(string submitted)
    {
        if (_busyAction.Value != null)
        {
            return;
        }

        var rawPrompt = submitted.Trim();
        var manualReference = _referenceImage.Value;
        var activeReference = manualReference ?? (_continueFromLatest.Value ? _currentImage.Value : null);
        var prompt = BuildInstructionText(rawPrompt, activeReference != null);

        if (string.IsNullOrWhiteSpace(prompt))
        {
            ShowError("Missing prompt", "Add an image reference or type what you want to create.");
            return;
        }

        _composer.Value = "";
        _busyAction.Value = activeReference == null ? "Generating image" : "Editing image";
        AddChatMessage(new ChatMessage(NewId(), RoleUser, BuildUserMessageText(rawPrompt, activeReference != null), null, NowLabel()));

        try
        {
            using var generator = new ImageGenerator(ImageGeneratorModel.Gemini25FlashImage);

            var config = new ImageGeneratorConfig
            {
                Prompt = BuildImagePrompt(prompt, activeReference != null),
                Width = SelectedSize(),
                Height = SelectedSize(),
                Background = SelectedBackground(),
                Quality = SelectedQuality(),
                Timeout = TimeSpan.FromMinutes(2)
            };

            if (!string.IsNullOrWhiteSpace(_negativePrompt.Value))
            {
                config.NegativePrompt = _negativePrompt.Value.Trim();
            }

            if (activeReference != null)
            {
                config.InputImages =
                [
                    new InputImage
                    {
                        Data = activeReference.Data,
                        MimeType = activeReference.MimeType,
                        Type = InputImageType.Normal
                    }
                ];
            }

            var results = await generator.GenerateImageAsync(config);
            var result = results.FirstOrDefault();

            if (result == null)
            {
                throw new InvalidOperationException("The image model did not return an image.");
            }

            var image = await NormalizeReferenceImageAsync(result.Data, result.MimeType, BuildImageFileName(result.MimeType, "generated"));
            _currentImage.Value = image;
            AddChatMessage(new ChatMessage(NewId(), RoleAssistant, activeReference == null ? "Generated image" : "Edited image", image, NowLabel()));
            SaveHistory(BuildHistoryPrompt(rawPrompt), image);

            if (manualReference != null)
            {
                _referenceImage.Value = manualReference;
                _continueFromLatest.Value = false;
            }
        }
        catch (Exception ex)
        {
            ShowError("Image generation failed", ex);
            AddChatMessage(new ChatMessage(NewId(), RoleAssistant, $"Image generation failed: {ex.Message}", null, NowLabel(), IsError: true));
        }
        finally
        {
            _busyAction.Value = null;
        }
    }

    private async Task SubmitSelectedAreaEditAsync()
    {
        if (_busyAction.Value != null)
        {
            return;
        }

        var source = _currentImage.Value;
        if (source == null)
        {
            ShowError("Missing image", "Generate an image before editing a selected area.");
            return;
        }

        var prompt = _selectionPrompt.Value.Trim();
        if (string.IsNullOrWhiteSpace(prompt))
        {
            ShowError("Missing edit request", "Write what should change inside the selected area.");
            return;
        }

        _busyAction.Value = "Editing selected area";
        AddChatMessage(new ChatMessage(NewId(), RoleUser, $"Selected area edit: {BuildSelectionLabel()}\n{prompt}", null, NowLabel()));

        try
        {
            var mask = await BuildSelectionMaskAsync(source);
            using var generator = new ImageGenerator(ImageGeneratorModel.Gemini25FlashImage);

            var inputImages = new List<InputImage>
            {
                new()
                {
                    Data = source.Data,
                    MimeType = source.MimeType,
                    Type = InputImageType.Normal
                },
                new()
                {
                    Data = mask.Data,
                    MimeType = mask.MimeType,
                    Type = InputImageType.Mask,
                    MaskDilution = 0.02
                }
            };

            if (_useReferenceForSelection.Value && _referenceImage.Value != null)
            {
                inputImages.Add(new InputImage
                {
                    Data = _referenceImage.Value.Data,
                    MimeType = _referenceImage.Value.MimeType,
                    Type = InputImageType.Normal,
                    Strength = 0.7
                });
            }

            var config = new ImageGeneratorConfig
            {
                Prompt = BuildSelectedAreaPrompt(prompt, _referenceImage.Value != null && _useReferenceForSelection.Value),
                InputImages = inputImages,
                Width = SelectedSize(),
                Height = SelectedSize(),
                Background = SelectedBackground(),
                Quality = SelectedQuality(),
                Timeout = TimeSpan.FromMinutes(2)
            };

            if (!string.IsNullOrWhiteSpace(_negativePrompt.Value))
            {
                config.NegativePrompt = _negativePrompt.Value.Trim();
            }

            var results = await generator.GenerateImageAsync(config);
            var result = results.FirstOrDefault();

            if (result == null)
            {
                throw new InvalidOperationException("The image model did not return an image.");
            }

            var image = await NormalizeReferenceImageAsync(result.Data, result.MimeType, BuildImageFileName(result.MimeType, "area-edit"));
            _currentImage.Value = image;
            AddChatMessage(new ChatMessage(NewId(), RoleAssistant, "Edited selected area", image, NowLabel()));
            SaveHistory($"Selected area: {BuildSelectionLabel()} - {prompt}", image);
        }
        catch (Exception ex)
        {
            ShowError("Selected area edit failed", ex);
            AddChatMessage(new ChatMessage(NewId(), RoleAssistant, $"Selected area edit failed: {ex.Message}", null, NowLabel(), IsError: true));
        }
        finally
        {
            _busyAction.Value = null;
        }
    }

    private async Task SubmitBrushAreaEditAsync(ImageEditorSaveArgs args)
    {
        if (_busyAction.Value != null)
        {
            return;
        }

        var source = _currentImage.Value;
        if (source == null)
        {
            ShowError("Missing image", "Generate an image before editing a brushed area.");
            return;
        }

        var prompt = _selectionPrompt.Value.Trim();
        if (string.IsNullOrWhiteSpace(prompt))
        {
            ShowError("Missing edit request", "Write what should change inside the brushed area.");
            return;
        }

        _busyAction.Value = "Editing brushed area";
        AddChatMessage(new ChatMessage(NewId(), RoleUser, $"Brush area edit\n{prompt}", null, NowLabel()));

        try
        {
            var brushImage = DecodeImageData(args.ImageData, "brush-mask-source.png");
            var mask = await BuildBrushMaskAsync(source, brushImage);

            using var generator = new ImageGenerator(ImageGeneratorModel.Flux1Fill);

            var inputImages = new List<InputImage>
            {
                new()
                {
                    Data = source.Data,
                    MimeType = source.MimeType,
                    Type = InputImageType.Normal
                },
                new()
                {
                    Data = mask.Data,
                    MimeType = mask.MimeType,
                    Type = InputImageType.Mask,
                    MaskDilution = 0.01
                }
            };

            if (_useReferenceForSelection.Value && _referenceImage.Value != null)
            {
                inputImages.Add(new InputImage
                {
                    Data = _referenceImage.Value.Data,
                    MimeType = _referenceImage.Value.MimeType,
                    Type = InputImageType.Normal,
                    Strength = 0.55
                });
            }

            var config = new ImageGeneratorConfig
            {
                Prompt = BuildSelectedAreaPrompt(prompt, _referenceImage.Value != null && _useReferenceForSelection.Value),
                InputImages = inputImages,
                Width = SelectedSize(),
                Height = SelectedSize(),
                Background = SelectedBackground(),
                Quality = SelectedQuality(),
                Timeout = TimeSpan.FromMinutes(2)
            };

            if (!string.IsNullOrWhiteSpace(_negativePrompt.Value))
            {
                config.NegativePrompt = _negativePrompt.Value.Trim();
            }

            var results = await generator.GenerateImageAsync(config);
            var result = results.FirstOrDefault();

            if (result == null)
            {
                throw new InvalidOperationException("The image model did not return an image.");
            }

            var image = await NormalizeReferenceImageAsync(result.Data, result.MimeType, BuildImageFileName(result.MimeType, "brush-edit"));
            _currentImage.Value = image;
            _brushResetKey.Value++;
            _brushCanUndo.Value = false;
            _brushCanRedo.Value = false;
            AddChatMessage(new ChatMessage(NewId(), RoleAssistant, "Edited brushed area", image, NowLabel()));
            SaveHistory($"Brush area: {prompt}", image);
        }
        catch (Exception ex)
        {
            ShowError("Brush area edit failed", ex);
            AddChatMessage(new ChatMessage(NewId(), RoleAssistant, $"Brush area edit failed: {ex.Message}", null, NowLabel(), IsError: true));
        }
        finally
        {
            _busyAction.Value = null;
        }
    }

    private int SelectedSize()
        => int.TryParse(_size.Value, out var size) ? size : 1024;

    private ImageBackground SelectedBackground()
        => _backgroundPreset.Value == "transparent" ? ImageBackground.Transparent : ImageBackground.Auto;

    private ImageQuality SelectedQuality()
        => _quality.Value switch
        {
            "low" => ImageQuality.Low,
            "medium" => ImageQuality.Medium,
            "high" => ImageQuality.High,
            _ => ImageQuality.Auto
        };

    private static async Task<ImageAttachment> NormalizeReferenceImageAsync(byte[] bytes, string mimeType, string fileName)
    {
        await using var input = new MemoryStream(bytes);
        using var image = await SixLabors.ImageSharp.Image.LoadAsync(input);

        image.Mutate(context =>
        {
            context.AutoOrient();

            if (Math.Max(image.Width, image.Height) > MaxReferenceImageDimension)
            {
                context.Resize(new ResizeOptions
                {
                    Mode = ResizeMode.Max,
                    Size = new Size(MaxReferenceImageDimension, MaxReferenceImageDimension)
                });
            }
        });

        await using var output = new MemoryStream();
        await image.SaveAsJpegAsync(output, new JpegEncoder { Quality = ReferenceJpegQuality });

        var safeName = Path.GetFileNameWithoutExtension(fileName);
        if (string.IsNullOrWhiteSpace(safeName))
        {
            safeName = "reference";
        }

        return new ImageAttachment(output.ToArray(), "image/jpeg", $"{safeName}.jpg");
    }

    private static string BuildDataUrl(ImageAttachment image)
        => $"data:{image.MimeType};base64,{Convert.ToBase64String(image.Data)}";

    private static ImageAttachment DecodeImageData(string imageData, string fileName)
    {
        var mimeType = "image/png";
        var base64 = imageData;
        var commaIndex = imageData.IndexOf(',', StringComparison.Ordinal);

        if (imageData.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && commaIndex > 0)
        {
            var semicolonIndex = imageData.IndexOf(';', StringComparison.Ordinal);
            if (semicolonIndex > 5 && semicolonIndex < commaIndex)
            {
                mimeType = imageData[5..semicolonIndex];
            }

            base64 = imageData[(commaIndex + 1)..];
        }

        return new ImageAttachment(Convert.FromBase64String(base64), mimeType, fileName);
    }

    private static async Task<ImageAttachment> BuildBrushMaskAsync(ImageAttachment source, ImageAttachment brushImage)
    {
        await using var sourceInput = new MemoryStream(source.Data);
        using var sourceImage = await SixLabors.ImageSharp.Image.LoadAsync(sourceInput);

        await using var brushInput = new MemoryStream(brushImage.Data);
        using var brush = await SixLabors.ImageSharp.Image.LoadAsync<SixLabors.ImageSharp.PixelFormats.Rgba32>(brushInput);

        if (brush.Width != sourceImage.Width || brush.Height != sourceImage.Height)
        {
            brush.Mutate(context =>
            {
                context.Resize(sourceImage.Width, sourceImage.Height);
            });
        }

        using var mask = new SixLabors.ImageSharp.Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(
            sourceImage.Width,
            sourceImage.Height,
            new SixLabors.ImageSharp.PixelFormats.Rgba32(0, 0, 0));

        var selected = 0;
        var white = new SixLabors.ImageSharp.PixelFormats.Rgba32(255, 255, 255);

        brush.ProcessPixelRows(mask, (brushAccessor, maskAccessor) =>
        {
            for (var y = 0; y < brushAccessor.Height; y++)
            {
                var brushRow = brushAccessor.GetRowSpan(y);
                var maskRow = maskAccessor.GetRowSpan(y);

                for (var x = 0; x < brushRow.Length; x++)
                {
                    if (IsBrushMaskPixel(brushRow[x]))
                    {
                        maskRow[x] = white;
                        selected++;
                    }
                }
            }
        });

        if (selected < 25)
        {
            throw new InvalidOperationException("Paint the area to edit before clicking Edit brushed area.");
        }

        await using var output = new MemoryStream();
        await mask.SaveAsJpegAsync(output, new JpegEncoder { Quality = 95 });

        return new ImageAttachment(output.ToArray(), "image/jpeg", "brush-mask.jpg");
    }

    private static bool IsBrushMaskPixel(SixLabors.ImageSharp.PixelFormats.Rgba32 pixel)
        => pixel.A > 80 && pixel.R > 180 && pixel.G < 120 && pixel.B > 150;

    private async Task<ImageAttachment> BuildSelectionMaskAsync(ImageAttachment source)
    {
        await using var input = new MemoryStream(source.Data);
        using var sourceImage = await SixLabors.ImageSharp.Image.LoadAsync(input);

        var width = sourceImage.Width;
        var height = sourceImage.Height;
        var x = (int)Math.Round(width * ClampPctValue(_selectionX.Value) / 100d);
        var y = (int)Math.Round(height * ClampPctValue(_selectionY.Value) / 100d);
        var w = Math.Max(1, (int)Math.Round(width * ClampPctValue(_selectionWidth.Value) / 100d));
        var h = Math.Max(1, (int)Math.Round(height * ClampPctValue(_selectionHeight.Value) / 100d));

        if (x + w > width)
        {
            w = width - x;
        }

        if (y + h > height)
        {
            h = height - y;
        }

        using var mask = new SixLabors.ImageSharp.Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(
            width,
            height,
            new SixLabors.ImageSharp.PixelFormats.Rgba32(0, 0, 0));

        var white = new SixLabors.ImageSharp.PixelFormats.Rgba32(255, 255, 255);
        mask.ProcessPixelRows(accessor =>
        {
            for (var rowIndex = y; rowIndex < y + h; rowIndex++)
            {
                var row = accessor.GetRowSpan(rowIndex);
                for (var columnIndex = x; columnIndex < x + w; columnIndex++)
                {
                    row[columnIndex] = white;
                }
            }
        });

        await using var output = new MemoryStream();
        await mask.SaveAsJpegAsync(output, new JpegEncoder { Quality = 95 });

        return new ImageAttachment(output.ToArray(), "image/jpeg", "selection-mask.jpg");
    }

    private void ClampSelectionToCanvas()
    {
        _selectionX.Value = ClampPctValue(_selectionX.Value);
        _selectionY.Value = ClampPctValue(_selectionY.Value);
        _selectionWidth.Value = Math.Clamp(_selectionWidth.Value, 5, 100);
        _selectionHeight.Value = Math.Clamp(_selectionHeight.Value, 5, 100);

        if (_selectionX.Value + _selectionWidth.Value > 100)
        {
            _selectionWidth.Value = 100 - _selectionX.Value;
        }

        if (_selectionY.Value + _selectionHeight.Value > 100)
        {
            _selectionHeight.Value = 100 - _selectionY.Value;
        }
    }

    private static double ClampPctValue(double value)
        => Math.Clamp(value, 0, 100);

    private static int Pct(double value)
        => (int)Math.Round(ClampPctValue(value));

    private bool HasActiveReference()
        => _referenceImage.Value != null || (_continueFromLatest.Value && _currentImage.Value != null);

    private string BuildReferenceStatusLabel()
    {
        if (_referenceImage.Value != null)
        {
            return $"Using uploaded source: {_referenceImage.Value.FileName}";
        }

        if (_continueFromLatest.Value && _currentImage.Value != null)
        {
            return "Using latest result as source";
        }

        if (_currentImage.Value != null)
        {
            return "Latest result available, not selected";
        }

        return "No source image selected";
    }

    private string BuildRecipeSummary()
        => $"{BuildViewLabel()} with {BuildBackgroundLabel()}. " +
           (_preserveProduct.Value ? "Product lock is on." : "Product changes are allowed.");

    private string BuildViewLabel()
        => _viewPreset.Value switch
        {
            "standard-3q-left" => "Standard 3/4 sample angle",
            "front" => "True front view",
            "three-quarter" => $"3/4 view, {AngleStrengthLabel()} angle",
            "angle-left" => $"Left angled view, {AngleStrengthLabel()} angle",
            "angle-right" => $"Right angled view, {AngleStrengthLabel()} angle",
            "side" => "Side view",
            "top-angle" => $"Top angle view, {AngleStrengthLabel()} angle",
            "detail" => "Detail close-up",
            _ => "Keep current view"
        };

    private string BuildBackgroundLabel()
        => _backgroundPreset.Value switch
        {
            "white" => "white background",
            "same" => "same background",
            "custom" => string.IsNullOrWhiteSpace(_customBackground.Value) ? "a different background" : _customBackground.Value.Trim(),
            "transparent" => "transparent background",
            _ => "auto background"
        };

    private string BuildQualityLabel()
        => _quality.Value switch
        {
            "low" => "Low",
            "medium" => "Medium",
            "high" => "High",
            _ => "Auto"
        };

    private string BuildSelectionLabel()
        => _selectionRegion.Value switch
        {
            "brush" => "Brushed mask",
            "legs" => "Legs",
            "handles" => "Handles",
            "doors" => "Doors and fronts",
            "shelves" => "Shelves/open area",
            _ => $"Custom {Pct(_selectionX.Value)}%, {Pct(_selectionY.Value)}%, {Pct(_selectionWidth.Value)}% x {Pct(_selectionHeight.Value)}%"
        };

    private string BuildSelectedAreaPrompt(string prompt, bool hasOriginalReference)
    {
        var referenceLine = hasOriginalReference
            ? "Use the extra original reference image only to copy the correct design details for the selected region."
            : "No extra original reference is provided, so infer the correction from the prompt and product style.";

        return $"""
               Edit only the masked/brushed area of the provided product image.
               The selected area is: {BuildSelectionLabel()}.
               User change request: {prompt}

               {referenceLine}
               Treat the mask as an edit mask, not as a visible object. Do not draw the mask outline, rectangle, brush color, or border in the final image.
               Keep every unmasked pixel visually unchanged: product body, doors, shelves, handles outside the mask, color, perspective, shadows, lighting, background, crop, and camera angle.
               Do not redesign the whole product. Do not change the 3/4 angle. Do not move the cabinet. Only repair the selected area.
               Blend the edited masked area naturally with matching perspective, material, lighting, and shadows.
               """;
    }

    private string BuildInstructionText(string userPrompt, bool hasReference)
    {
        var preset = BuildPresetInstruction(hasReference);

        if (string.IsNullOrWhiteSpace(userPrompt))
        {
            return hasReference ? preset : "";
        }

        if (string.IsNullOrWhiteSpace(preset))
        {
            return userPrompt;
        }

        return $"{userPrompt}\n\nSelected options:\n{preset}";
    }

    private string BuildPresetInstruction(bool hasReference)
    {
        var parts = new List<string>();

        if (_preserveProduct.Value && hasReference)
        {
            parts.Add("Preserve the exact product identity, silhouette, proportions, materials, colors, doors, drawers, handles, shelves, lighting, and visible design details. Do not substitute a different cabinet or change the product into a tall narrow unit.");
        }

        parts.Add(_viewPreset.Value switch
        {
            "standard-3q-left" => BuildStandardSampleAngleInstruction(),
            "front" => "Create a true straight-on orthographic front elevation. The camera must be exactly parallel to the product front face with zero yaw, zero side angle, and zero top-depth angle. Show only the flat front face: no visible left side, right side, top surface depth, side panels, or receding perspective. Keep all vertical lines perfectly vertical and all horizontal lines perfectly level.",
            "three-quarter" => $"Create a realistic 3/4 product view. {BuildAngleStrengthInstruction("one side face")} Use natural depth and clean product photography perspective.",
            "angle-left" => $"Create an angled product view from the front-left side. {BuildAngleStrengthInstruction("left side face")} Keep the front of the product dominant and readable.",
            "angle-right" => $"Create an angled product view from the front-right side. {BuildAngleStrengthInstruction("right side face")} Keep the front of the product dominant and readable.",
            "side" => "Create a side view of the product. Show the side profile clearly while preserving the product materials and proportions.",
            "top-angle" => $"Create an elevated angled product view. {BuildTopAngleInstruction()} Show the front face and visible top surface with realistic perspective.",
            "detail" => "Create a close-up detail view focused on the product materials, handles, doors, drawers, and craftsmanship.",
            _ => hasReference ? "Keep the current camera angle and perspective from the reference image." : ""
        });

        parts.Add(BuildBackgroundInstruction());

        return string.Join("\n", parts.Where(part => !string.IsNullOrWhiteSpace(part)));
    }

    private string BuildAngleStrengthInstruction(string sideFace)
        => _angleStrength.Value switch
        {
            "soft" => $"Use about a 15-20 degree camera yaw. Show a small but clear {sideFace}, around 10-15% of the product width.",
            "deep" => $"Use the same catalog angle as the provided example: a front-left/front-right 3/4 furniture render with about a 30-35 degree camera yaw. Keep the product mostly front-facing, with the front face taking about 70-80% of the visible product width and a clear {sideFace} taking about 20-30%. The camera should be level at product height, not top-down, with straight vertical edges and natural room perspective.",
            _ => $"Use about a 25-30 degree camera yaw. Show a clear {sideFace}, around 18-25% of the product width, while keeping most of the front face visible."
        };

    private static string BuildStandardSampleAngleInstruction()
        => """
           Create the standard furniture catalog 3/4 angle matching the user's sample.
           Camera: level at product center height, no top-down tilt, no low-angle tilt.
           Yaw: about 32 degrees from straight front.
           Composition: front face remains dominant at about 75% of visible product width, with the left side panel clearly visible at about 25%.
           Perspective: vertical edges stay vertical, horizontal edges recede naturally to the right, and the product sits squarely on the floor.
           This is not a side view and not a straight-on front view.
           """;

    private string BuildTopAngleInstruction()
        => _angleStrength.Value switch
        {
            "soft" => "Use a soft elevated camera, about 15 degrees above eye level.",
            "deep" => "Use a strong elevated camera, about 40 degrees above eye level, so the top surface is clearly visible.",
            _ => "Use a clear elevated camera, about 25 degrees above eye level, so the top surface is visible."
        };

    private string BuildAngleCompositionRule()
    {
        if (_angleStrength.Value == "deep")
        {
            return "Match the example angle every time: a level camera, front-dominant 3/4 furniture catalog view, with a visible side panel and natural depth. Do not turn it into a side view, do not make it nearly flat/front-on, and do not change the product shape.";
        }

        return "The front face must remain dominant and readable while the selected side/top angle is visible.";
    }

    private string BuildBackgroundInstruction()
        => _backgroundPreset.Value switch
        {
            "white" => "Use a clean white studio background. Do not include the original room background.",
            "same" when _viewPreset.Value == "front" => "Keep the same background style from the reference image, but redraw or adjust the room so the product remains perfectly front-facing.",
            "same" when IsAnglePreset(_viewPreset.Value) => "Keep the same background style from the reference image, but redraw or adjust the room perspective so it supports the selected angled product camera.",
            "same" => "Keep the same background style from the reference image.",
            "custom" => string.IsNullOrWhiteSpace(_customBackground.Value)
                ? "Use a different realistic background that fits the product."
                : $"Use this different background: {_customBackground.Value.Trim()}.",
            "transparent" => "Isolate the product on a transparent background.",
            _ => ""
        };

    private string BuildUserMessageText(string userPrompt, bool hasReference)
    {
        var preset = BuildPresetLabel();
        var referenceNote = hasReference ? "\nReference image attached." : "";

        if (string.IsNullOrWhiteSpace(userPrompt))
        {
            return $"{preset}{referenceNote}";
        }

        return $"{userPrompt}\n\n{preset}{referenceNote}";
    }

    private string BuildHistoryPrompt(string userPrompt)
        => string.IsNullOrWhiteSpace(userPrompt) ? BuildPresetLabel() : userPrompt;

    private void AddChatMessage(ChatMessage message)
    {
        var existing = _messages.Value;
        var keep = Math.Max(0, MaxChatMessages - 1);
        var next = existing
            .Skip(Math.Max(0, existing.Count - keep))
            .ToList();

        next.Add(message);
        _messages.Value = next;
    }

    private string BuildPresetLabel()
    {
        var view = _viewPreset.Value switch
        {
            "standard-3q-left" => "Standard 3/4 sample",
            "front" => "True front view",
            "three-quarter" => "3/4 view",
            "angle-left" => "Angle view left",
            "angle-right" => "Angle view right",
            "side" => "Side view",
            "top-angle" => "Top angle view",
            "detail" => "Detail close-up",
            _ => "Keep current view"
        };

        if (IsAnglePreset(_viewPreset.Value) && _viewPreset.Value != "standard-3q-left")
        {
            view = $"{view} ({AngleStrengthLabel()})";
        }

        var background = _backgroundPreset.Value switch
        {
            "white" => "white background",
            "same" => "same background",
            "custom" => "different background",
            "transparent" => "transparent background",
            _ => "auto background"
        };

        return $"{view} / {background}";
    }

    private string AngleStrengthLabel()
        => _angleStrength.Value switch
        {
            "soft" => "soft",
            "deep" => "sample",
            _ => "strong"
        };

    private void SaveHistory(string prompt, ImageAttachment image)
    {
        var item = new HistoryItem(NewId(), prompt, BuildPresetLabel(), image, NowLabel());
        var next = new List<HistoryItem> { item };
        next.AddRange(_history.Value.Take(MaxHistoryItems - 1));
        _history.Value = next;
    }

    private static bool IsAnglePreset(string preset)
        => preset is "standard-3q-left" or "three-quarter" or "angle-left" or "angle-right" or "top-angle";

    private string BuildImagePrompt(string prompt, bool hasReference)
    {
        if (!hasReference)
        {
            return prompt;
        }

        if (_viewPreset.Value == "front" || IsFrontViewRequest(prompt))
        {
            return $"""
                   Use the reference image as source material for the main object only. Create a new true straight-on front elevation of that object.
                   Preserve the object's identity, proportions, materials, colors, doors, drawers, handles, shelves, lighting, and visible design details.
                   Do not preserve the original camera angle, room perspective, side view, top-depth view, or any diagonal/receding product perspective.
                   The product camera must be exactly centered and parallel to the front plane. Show only the flat front face, with no visible left side, right side, top surface depth, side panels, or vanishing point.
                   All vertical product edges must be perfectly vertical. All horizontal product edges must be perfectly level.
                   The result should look like a centered orthographic catalog elevation, not a 3/4 render.
                   User request: {prompt}
                   """;
        }

        if (IsAnglePreset(_viewPreset.Value))
        {
            return $"""
                   Use the reference image as source material for the exact same product and scene. Redraw only the camera/viewpoint to the selected standard furniture angle.
                   Preserve the exact product type, aspect ratio, width, height, proportions, silhouette, materials, colors, door/drawer layout, handles, shelves, legs, and visible design details.
                   Do not invent a different cabinet, do not change the product from wide to tall or tall to wide, and do not remove major doors, drawers, shelves, legs, or handles.
                   {BuildAngleCompositionRule()}
                   User request: {prompt}
                   """;
        }

        return $"Edit the provided reference image according to this request. Preserve the important subject, identity, and composition unless the request says otherwise. Request: {prompt}";
    }

    private static bool IsFrontViewRequest(string prompt)
    {
        var text = prompt.ToLowerInvariant();
        return text.Contains("front view")
               || text.Contains("front-facing")
               || text.Contains("front facing")
               || text.Contains("straight on")
               || text.Contains("straight-on")
               || text.Contains("only front")
               || text.Contains("orthographic")
               || text.Contains("elevation");
    }

    private static string BuildImageFileName(string mimeType, string prefix)
    {
        var extension = mimeType.ToLowerInvariant() switch
        {
            "image/png" => "png",
            "image/webp" => "webp",
            "image/gif" => "gif",
            _ => "jpg"
        };

        return $"{prefix}-{DateTimeOffset.Now:yyyyMMdd-HHmmss}.{extension}";
    }

    private static string NewId()
        => Guid.NewGuid().ToString("N");

    private static string NowLabel()
        => DateTimeOffset.Now.ToString("HH:mm");

    private void ShowError(string title, Exception ex)
    {
        Log.Instance.Error($"{title}: {ex}");
        ShowError(title, ex.Message);
    }

    private void ShowError(string title, string message)
    {
        _errorMessage.Value = $"{title}: {message}";
        _errorOpen.Value = true;
    }
}
