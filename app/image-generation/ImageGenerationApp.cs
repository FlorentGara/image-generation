return await App.Run(args);

// Determines which clients share an app instance. `UserId` is auto-filled per authenticated
// user (so each user gets their own instance); add more fields to partition further, or
// leave the record empty to have every client share a single instance.
public record SessionIdentity(string UserId);

// Per-client data, auto-mapped from URL query params (e.g. `?name=Alice` -> `Name`).
public record ClientParameters(string Name);

[App]
public class ImageGenerationApp(IApp<SessionIdentity, ClientParameters> app)
{
    private UI UI { get; } = new(app, new Theme());
    private Audio Audio { get; } = new(app);

    private readonly Reactive<string> _name = new("");
    private readonly Reactive<string> _prompt = new("A serene Nordic landscape at dusk, soft mist drifting over a fjord, pastel sky reflected in still water");
    private readonly Reactive<byte[]?> _imageData = new(null);
    private readonly Reactive<string?> _imageMime = new(null);
    private readonly Reactive<string> _transcript = new("");
    private readonly Reactive<string> _description = new("");
    private readonly Reactive<string?> _busyAction = new(null);
    private readonly Reactive<bool> _recording = new(false);
    private readonly Reactive<bool> _errorOpen = new(false);
    private readonly Reactive<string> _errorMessage = new("");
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

        Audio.UseSpeechRecognition(SpeechRecognizerModel.Whisper2, language: "en-US");
        Audio.SpeechRecognizedAsync += async args =>
        {
            _transcript.Value = args.Text;
            await EditImageWithTranscriptAsync(args.Text);
        };

        // The body below is example content - replace it freely.
        UI.Root([Page.Default],
            content: view =>
            {
                view.Box([
                    "relative min-h-screen w-full",
                    "bg-[radial-gradient(ellipse_at_top_left,rgba(186,230,253,0.55),transparent_55%),radial-gradient(ellipse_at_bottom_right,rgba(252,231,243,0.55),transparent_55%)]",
                    "theme-dark:bg-[radial-gradient(ellipse_at_15%_20%,rgba(56,189,248,0.28),transparent_60%),radial-gradient(ellipse_at_85%_85%,rgba(217,70,239,0.28),transparent_60%),radial-gradient(ellipse_at_50%_50%,rgba(251,146,60,0.12),transparent_70%),linear-gradient(135deg,rgb(2,6,23),rgb(24,4,53))]"
                ], content: view =>
                {
                    view.Box(["absolute top-4 right-4 z-20"], content: view =>
                    {
                        view.Button([Button.GhostMd, Button.Icon, "hover:bg-foreground/10"],
                            onClick: ToggleThemeAsync,
                            content: v => v.Icon([Icon.Default], name: _theme.Value == Constants.DarkTheme ? "sun" : "moon"));
                    });

                    view.Column([Container.Xl2, Layout.Center, "py-14 px-4 gap-6 w-full"], content: view =>
                    {
                        view.Text([
                            "block text-center text-6xl md:text-7xl font-bold tracking-tight",
                            "text-sky-700 theme-dark:text-sky-300",
                            "[text-shadow:0_0_18px_rgba(14,165,233,0.55),0_0_36px_rgba(14,165,233,0.30)] theme-dark:[text-shadow:0_0_30px_rgba(125,211,252,0.45)]",
                            "motion-[0:translate-y-0,50:translate-y-[-4px],100:translate-y-0] motion-duration-2800ms motion-stagger-120ms motion-per-letter-loop motion-ease-ease-in-out"
                        ], string.IsNullOrWhiteSpace(_name.Value) ? "Hello!" : $"Hello, {_name.Value}!");

                        view.TextField(
                            [Input.Default, "max-w-md self-center w-full"],
                            placeholder: "Enter your name",
                            value: _name.Value,
                            onValueChange: async value => _name.Value = value);

                        view.ActionButton([Button.GhostMd, Button.IconLeft, "self-center hover:bg-foreground/10"],
                            action: ActionKind.CaptureImage,
                            options: new CaptureImageActionOptions
                            {
                                Format = ClientImageCaptureFormat.Jpeg,
                                Quality = 0.9,
                                Width = 1024,
                                Height = 1024
                            },
                            onActionComplete: async result =>
                            {
                                if (result is ImageCaptureActionEvent img && img.Success && img.Data != null && img.Mime != null)
                                {
                                    _imageData.Value = Convert.FromBase64String(img.Data);
                                    _imageMime.Value = img.Mime;
                                }
                            },
                            content: v =>
                            {
                                v.Icon([Icon.Default], name: "camera");
                                v.Text(text: "Capture image from Camera");
                            });

                        view.Row(["items-center gap-3 max-w-md self-center w-full"], content: view =>
                        {
                            view.Box(["flex-1 border-t border-foreground/30"]);
                            view.Text([Text.Caption, "uppercase tracking-wider"], "or");
                            view.Box(["flex-1 border-t border-foreground/30"]);
                        });

                        view.Column([Layout.Column.Sm, "max-w-md self-center w-full"], content: view =>
                        {
                            view.Button(
                                [Button.GhostMd, Button.IconLeft, "self-center hover:bg-foreground/10"],
                                disabled: _busyAction.Value != null || string.IsNullOrWhiteSpace(_prompt.Value),
                                onClick: GenerateImageAsync,
                                content: v =>
                                {
                                    if (_busyAction.Value == "generate") v.Box([Icon.Spinner]);
                                    else v.Icon([Icon.Default], name: "sparkles");
                                    v.Text(text: _busyAction.Value == "generate" ? "Generating..." : "Generate image from Prompt");
                                });

                            view.TextField(
                                [Input.Default],
                                placeholder: "Describe an image to generate",
                                value: _prompt.Value,
                                onValueChange: async value => _prompt.Value = value);
                        });

                        if (_imageData.Value != null && _imageMime.Value != null)
                        {
                            view.Image(style: ["max-w-2xl self-center w-full h-auto", Tokens.Radius.Lg], data: _imageData.Value, mimeType: _imageMime.Value, alt: "Current image");

                            view.Row([Layout.Row.Md, "self-center flex-wrap items-center justify-center"], content: view =>
                            {
                                view.PushToTalkButton(
                                    [Button.GhostMd, Button.IconLeft, "hover:bg-foreground/10", _recording.Value ? "text-red-500" : ""],
                                    disabled: _busyAction.Value != null,
                                    audioOptions: new ClientAudioCaptureOptions
                                    {
                                        AutoGainControl = true,
                                        NoiseSuppression = true,
                                        EchoCancellation = true,
                                        TargetIds = [app.ClientContext.SessionId]
                                    },
                                    onCaptureStart: async e =>
                                    {
                                        _recording.Value = true;
                                        _transcript.Value = "";
                                    },
                                    onCaptureStop: async e =>
                                    {
                                        _recording.Value = false;
                                        _busyAction.Value = "transcribing";
                                    },
                                    content: v =>
                                    {
                                        if (_busyAction.Value is "modify" or "transcribing") v.Box([Icon.Spinner]);
                                        else v.Icon([Icon.Default], name: "mic");
                                        v.Text(text:
                                            _recording.Value ? "Listening..." :
                                            _busyAction.Value == "transcribing" ? "Transcribing..." :
                                            _busyAction.Value == "modify" ? "Modifying..." :
                                            "Modify with Voice");
                                    });

                                view.Button(
                                    [Button.GhostMd, Button.IconLeft, "hover:bg-foreground/10"],
                                    disabled: _busyAction.Value != null,
                                    onClick: DescribeImageAsync,
                                    content: v =>
                                    {
                                        if (_busyAction.Value == "describe") v.Box([Icon.Spinner]);
                                        else v.Icon([Icon.Default], name: "audio-lines");
                                        v.Text(text: _busyAction.Value == "describe" ? "Describing..." : "Describe Image");
                                    });
                            });

                            if (!string.IsNullOrEmpty(_transcript.Value))
                            {
                                view.Text([Text.Caption, "italic self-center max-w-2xl text-center"], $"“{_transcript.Value}”");
                            }

                            if (!string.IsNullOrEmpty(_description.Value))
                            {
                                view.Text([Text.Body, "italic self-center max-w-2xl text-center"], _description.Value);
                            }
                        }
                    });

                    view.Toast(
                        open: _errorOpen.Value,
                        onOpenChange: async open => _errorOpen.Value = open ?? false,
                        durationMs: 6000,
                        title: "Something went wrong",
                        description: _errorMessage.Value,
                        showClose: true,
                        toastStyle: [Toast.Base, "border-error"],
                        viewportStyle: [Toast.ViewportBottomCenter],
                        titleStyle: [Toast.Title, "text-error"],
                        descriptionStyle: [Toast.Description],
                        closeStyle: [Toast.Close]);
                });
            });
    }

    private async Task ToggleThemeAsync()
    {
        var next = _theme.Value == Constants.DarkTheme ? Constants.LightTheme : Constants.DarkTheme;

        if (await ClientFunctions.SetThemeAsync(next))
        {
            _theme.Value = next;
        }
    }

    private async Task GenerateImageAsync()
    {
        _busyAction.Value = "generate";

        try
        {
            using var generator = new ImageGenerator(ImageGeneratorModel.Gemini25FlashImage);

            var results = await generator.GenerateImageAsync(new ImageGeneratorConfig
            {
                Prompt = _prompt.Value,
                Width = 1024,
                Height = 1024
            });

            _imageData.Value = results[0].Data;
            _imageMime.Value = results[0].MimeType;
        }
        catch (Exception ex)
        {
            ShowError("Image generation failed", ex);
        }
        finally
        {
            _busyAction.Value = null;
        }
    }

    private async Task EditImageWithTranscriptAsync(string transcript)
    {
        if (string.IsNullOrWhiteSpace(transcript) || _imageData.Value == null || _imageMime.Value == null)
        {
            if (_busyAction.Value == "transcribing")
            {
                _busyAction.Value = null;
            }

            return;
        }

        _busyAction.Value = "modify";

        try
        {
            using var editor = new ImageGenerator(ImageGeneratorModel.Gemini25FlashImage);
            var edited = await editor.GenerateImageAsync(new ImageGeneratorConfig
            {
                Prompt = transcript,
                InputImages = [new InputImage { Data = _imageData.Value, MimeType = _imageMime.Value, Type = InputImageType.Normal }],
                Width = 1024,
                Height = 1024
            });

            _imageData.Value = edited[0].Data;
            _imageMime.Value = edited[0].MimeType;
        }
        catch (Exception ex)
        {
            ShowError("Voice edit failed", ex);
        }
        finally
        {
            _busyAction.Value = null;
        }
    }

    private async Task DescribeImageAsync()
    {
        if (_imageData.Value == null)
        {
            return;
        }

        _busyAction.Value = "describe";

        try
        {
            var ctx = new KernelContext()
                .Add(new MessageBlock(MessageBlockRole.User,
                    [new ImagePart(_imageData.Value, _imageMime.Value ?? "image/jpeg")]));

            var greetingPrefix = string.IsNullOrWhiteSpace(_name.Value)
                ? ""
                : $"Begin by greeting {_name.Value} by name, then ";

            var (text, _) = await Emerge.Run<string>(LLMModel.Gemini25Flash, ctx, pass =>
            {
                pass.Command = $"{greetingPrefix}describe what you see in this image in exactly three sentences using a neutral, observational tone";
            }).FinalAsync();

            _description.Value = text;
            _busyAction.Value = null;

            _ = SpeakDescriptionAsync(text);
        }
        catch (Exception ex)
        {
            ShowError("Image description failed", ex);
        }
        finally
        {
            if (_busyAction.Value == "describe")
            {
                _busyAction.Value = null;
            }
        }
    }

    private async Task SpeakDescriptionAsync(string text)
    {
        try
        {
            using var tts = new SpeechGenerator(SpeechGeneratorModel.Gemini25ProTts);

            await foreach (var audio in tts.GenerateSpeechAsync(new SpeechGeneratorConfig
            {
                Text = text,
                VoiceId = tts.VoiceIds[Random.Shared.Next(tts.VoiceIds.Count)],
                Instructions = "Speak with a very strong and fast Mid-Atlantic (Transatlantic) accent"
            }))
            {
                Audio.SendSpeech(audio);
            }
        }
        catch (Exception ex)
        {
            ShowError("Image description audio failed", ex);
        }
    }

    private void ShowError(string title, Exception ex)
    {
        Log.Instance.Error($"{title}: {ex}");
        _errorMessage.Value = $"{title}: {ex.Message}";
        _errorOpen.Value = true;
    }
}
