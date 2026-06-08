#pragma warning disable CS1591

// ReSharper disable once CheckNamespace
// ReSharper disable MemberHidesStaticFromOuterClass

namespace Themes.Ikon;

public static class Helper
{
    public static string Join(params string?[] parts)
        => string.Join(' ', parts.Where(p => !string.IsNullOrWhiteSpace(p)));
}

public sealed partial class Theme : ITheme
{
    public string DefaultIconLibrary => "lucide";

    public string Css =>
        """
        @import url('https://fonts.googleapis.com/css2?family=Inter:ital,wght@0,400;0,500;0,600;0,700;1,400;1,500;1,600;1,700&display=swap');
        @import url('https://fonts.googleapis.com/css2?family=Poppins:ital,wght@0,400;0,500;0,600;0,700;1,400;1,500;1,600;1,700&display=swap');
        @import url('https://fonts.googleapis.com/css2?family=Crimson+Pro:ital,wght@0,400;0,500;0,600;0,700;1,400;1,500;1,600;1,700&display=swap');
        @import url('https://fonts.googleapis.com/css2?family=JetBrains+Mono:ital,wght@0,400;0,500;0,600;0,700;1,400;1,500;1,600;1,700&display=swap');

        :root {
            --font-body: "Inter", system-ui, -apple-system, BlinkMacSystemFont, sans-serif;
            --font-display: "Poppins", system-ui, -apple-system, BlinkMacSystemFont, sans-serif;
            --font-serif: "Crimson Pro", ui-serif, Georgia, Cambria, "Times New Roman", Times, serif;
            --font-mono: "JetBrains Mono", SFMono-Regular, Menlo, Monaco, Consolas, monospace;
            --font-sans: var(--font-body);
            --font-heading: var(--font-display);

            /* Radii — all derived from --radius-base */
            --radius-base: 0.625rem;
            --radius-xxs:  calc(var(--radius-base) * 0.333);
            --radius-xs:   calc(var(--radius-base) * 0.5);
            --radius-sm:   calc(var(--radius-base) * 0.667);
            --radius-md:   var(--radius-base);
            --radius-lg:   calc(var(--radius-base) * 1.333);
            --radius-xl:   calc(var(--radius-base) * 2);
            --radius-2xl:  calc(var(--radius-base) * 2.667);
            --radius-3xl:  calc(var(--radius-base) * 3.333);
            --radius-4xl:  calc(var(--radius-base) * 4);
            --radius-full: 9999px;
            --radius-none: 0;

            --shadow-2xs:   0 1px 2px rgb(0 0 0 / 0.04);
            --shadow-xs:    0 1px 2px rgb(0 0 0 / 0.05);
            --shadow-sm:    0 1px 3px rgb(0 0 0 / 0.08), 0 1px 2px rgb(0 0 0 / 0.04);
            --shadow-md:    0 4px 6px rgb(0 0 0 / 0.06), 0 2px 4px rgb(0 0 0 / 0.04);
            --shadow-lg:    0 10px 15px rgb(0 0 0 / 0.08), 0 4px 6px rgb(0 0 0 / 0.04);
            --shadow-xl:    0 20px 25px rgb(0 0 0 / 0.08), 0 8px 10px rgb(0 0 0 / 0.04);
            --shadow-2xl:   0 25px 50px rgb(0 0 0 / 0.16);
            --shadow-3xl:   0 35px 60px rgb(0 0 0 / 0.2);
            --shadow-inner: inset 0 2px 4px rgb(0 0 0 / 0.04);

            /* Colour scales */

            /* Brand */
            --brand-25:  #fdfaff;
            --brand-50:  #f9f5ff;
            --brand-100: #f4ebff;
            --brand-200: #e9d7fe;
            --brand-300: #d6bbfb;
            --brand-400: #b692f6;
            --brand-500: #9d76ed;
            --brand-600: #7e56d8;
            --brand-700: #6840c6;
            --brand-800: #52379e;
            --brand-900: #422f7d;
            --brand-950: #2b1b5e;

            /* Neutral */
            --neutral-25:  #fcfcfc;
            --neutral-50:  #f7f7f7;
            --neutral-100: #f5f5f5;
            --neutral-200: #e5e5e5;
            --neutral-300: #d6d6d6;
            --neutral-400: #a3a3a3;
            --neutral-500: #737373;
            --neutral-600: #525252;
            --neutral-700: #424242;
            --neutral-800: #282828;
            --neutral-900: #141414;
            --neutral-950: #0f0f0f;

            /* Error */
            --error-25:  #fffaf9;
            --error-50:  #fef2f1;
            --error-100: #fee3e1;
            --error-200: #fecdc9;
            --error-300: #fca19b;
            --error-400: #f97066;
            --error-500: #f04437;
            --error-600: #d92c20;
            --error-700: #b32218;
            --error-800: #901f17;
            --error-900: #7a2619;
            --error-950: #54150c;

            /* Success */
            --success-25:  #f6fef9;
            --success-50:  #ecfcf2;
            --success-100: #dbf9e6;
            --success-200: #aaefc6;
            --success-300: #75dfa6;
            --success-400: #47cd89;
            --success-500: #17b169;
            --success-600: #069454;
            --success-700: #057647;
            --success-800: #075d39;
            --success-900: #074c30;
            --success-950: #043320;

            /* Warning */
            --warning-25:  #fffcf5;
            --warning-50:  #fff9eb;
            --warning-100: #feefc6;
            --warning-200: #fede88;
            --warning-300: #fec84a;
            --warning-400: #fcb022;
            --warning-500: #f78f08;
            --warning-600: #db6803;
            --warning-700: #b54707;
            --warning-800: #93370c;
            --warning-900: #792d0d;
            --warning-950: #4e1d08;

            /* Info */
            --info-25:  #F5FBFF;
            --info-50:  #F0F9FF;
            --info-100: #E0F2FE;
            --info-200: #B9E6FE;
            --info-300: #7CD4FD;
            --info-400: #36BFFA;
            --info-500: #0BA5EC;
            --info-600: #0086C9;
            --info-700: #026AA2;
            --info-800: #065986;
            --info-900: #0B4A6F;
            --info-950: #062C41;

            /* Accent */
            --accent-25:  #fffbeb;
            --accent-50:  #fef3c7;
            --accent-100: #fde68a;
            --accent-200: #fcd34d;
            --accent-300: #fbbf24;
            --accent-400: #f59e0b;
            --accent-500: #d97706;
            --accent-600: #b45309;
            --accent-700: #92400e;
            --accent-800: #78350f;
            --accent-900: #633112;
            --accent-950: #4a230a;

            /* Fixed brand button tokens — never overridden in dark theme */
            --bg-brand-solid-fixed:       var(--brand-600);
            --bg-brand-solid-fixed-hover: var(--brand-700);

            /* Background semantic tokens - light theme */
            --bg-background:           var(--neutral-25);
            --bg-surface:              var(--neutral-50);
            --bg-card:                 var(--color-white);
            --bg-popover:              var(--color-white);
            --bg-overlay:              var(--neutral-950);
            --bg-neutral-muted:        var(--neutral-900);
            --bg-primary:              var(--color-white);
            --bg-primary-alt:          var(--color-white);
            --bg-primary-hover:        var(--neutral-50);
            --bg-primary-solid:        var(--neutral-950);
            --bg-secondary:            var(--neutral-50);
            --bg-secondary-hover:      var(--neutral-100);
            --bg-secondary-solid:      var(--neutral-600);
            --bg-tertiary:             var(--neutral-100);
            --bg-tertiary-hover:       var(--neutral-200);
            --bg-quaternary:           var(--neutral-200);
            --bg-muted:                var(--neutral-50);
            --bg-active:               var(--neutral-50);
            --bg-accent:               var(--neutral-100);
            --bg-transparent:          transparent;
            --bg-transparent-hover:    var(--neutral-50);
            --bg-disabled:             var(--neutral-100);
            --bg-disabled-subtle:      var(--neutral-50);
            --bg-brand-primary:        var(--brand-50);
            --bg-brand-primary-alt:    var(--brand-50);
            --bg-brand-secondary:      var(--brand-100);
            --bg-brand-hover:          var(--brand-200);
            --bg-brand-selected:       var(--brand-50);
            --bg-brand-section:        var(--brand-800);
            --bg-brand-section-subtle: var(--brand-700);
            --bg-brand-solid:          var(--brand-600);
            --bg-brand-solid-hover:    var(--brand-700);
            --bg-brand-button:         var(--brand-600);
            --bg-brand-button-hover:   var(--brand-700);
            --bg-error-primary:        var(--error-50);
            --bg-error-secondary:      var(--error-100);
            --bg-error-solid:          var(--error-600);
            --bg-error-solid-hover:    var(--error-700);
            --bg-error-button:         var(--error-600);
            --bg-error-button-hover:   var(--error-700);
            --text-error-button:       var(--color-white);
            --bg-success-primary:      var(--success-50);
            --bg-success-secondary:    var(--success-100);
            --bg-success-solid:        var(--success-600);
            --bg-success-solid-hover:  var(--success-700);
            --bg-success-subtle:       var(--success-50);
            --bg-success-button:       var(--success-600);
            --bg-success-button-hover: var(--success-700);
            --text-success-button:     var(--color-white);
            --bg-warning-primary:      var(--warning-50);
            --bg-warning-secondary:    var(--warning-100);
            --bg-warning-solid:        var(--warning-600);
            --bg-warning-solid-hover:  var(--warning-700);
            --bg-warning-button:       var(--warning-600);
            --bg-warning-button-hover: var(--warning-700);
            --text-warning-button:     var(--color-white);
            --bg-info-primary:         var(--info-50);
            --bg-info-secondary:       var(--info-100);
            --bg-info-solid:           var(--info-500);
            --bg-info-solid-hover:     var(--info-700);
            --bg-info-button:          var(--info-600);
            --bg-info-button-hover:    var(--info-700);
            --text-info-button:        var(--color-white);

            /* Border semantic tokens - light theme */
            --border-primary:           var(--neutral-300);
            --border-secondary:         var(--neutral-200);
            --border-tertiary:          var(--neutral-100);
            --border-input:             var(--neutral-200);
            --border-disabled:          var(--neutral-200);
            --border-disabled-subtle:   var(--neutral-100);
            --border-focus-ring:        var(--brand-500);
            --border-brand:             var(--brand-500);
            --border-brand-alt:         var(--brand-600);
            --border-brand-secondary:   var(--brand-200);
            --border-error:             var(--error-500);
            --border-error-secondary:   var(--error-300);
            --border-error-subtle:      var(--error-200);
            --border-success:           var(--success-500);
            --border-success-secondary: var(--success-300);
            --border-success-subtle:    var(--success-200);
            --border-warning:           var(--warning-500);
            --border-warning-secondary: var(--warning-300);
            --border-warning-subtle:    var(--warning-200);
            --border-info:              var(--info-500);
            --border-info-secondary:    var(--info-300);
            --border-info-subtle:       var(--info-200);

            /* Foreground semantic tokens - for icons and UI elements (not text).
               These have different contrast values optimized for iconography. */
            --fg-brand-primary:         var(--brand-600);
            --fg-brand-primary-alt:     var(--brand-600);
            --fg-brand-secondary:       var(--brand-500);
            --fg-brand-secondary-hover: var(--brand-600);
            --fg-disabled:              var(--neutral-400);
            --fg-disabled-subtle:       var(--neutral-300);
            --fg-error-primary:         var(--error-600);
            --fg-error-secondary:       var(--error-500);
            --fg-primary:               var(--neutral-900);
            --fg-quaternary:            var(--neutral-400);
            --fg-quaternary-hover:      var(--neutral-500);
            --fg-secondary:             var(--neutral-700);
            --fg-secondary-hover:       var(--neutral-800);
            --fg-success-primary:       var(--success-600);
            --fg-success-secondary:     var(--success-500);
            --fg-tertiary:              var(--neutral-600);
            --fg-tertiary-hover:        var(--neutral-700);
            --fg-warning-primary:       var(--warning-600);
            --fg-warning-secondary:     var(--warning-500);
            --fg-white:                 var(--color-white);

            /* Text semantic tokens - light theme */
            --text-foreground:            var(--text-secondary);
            --text-primary:               var(--neutral-900);
            --text-secondary:             var(--neutral-700);
            --text-tertiary:              var(--neutral-600);
            --text-quaternary:            var(--neutral-500);
            --text-white:                 var(--color-white);
            --text-secondary-hover:       var(--neutral-800);
            --text-tertiary-hover:        var(--neutral-700);
            --text-card-foreground:       var(--neutral-800);
            --text-popover-foreground:    var(--neutral-800);
            --text-muted-foreground:      var(--neutral-500);
            --text-accent-foreground:     var(--neutral-900);
            --text-secondary-foreground:  var(--neutral-500);
            --text-placeholder:           var(--neutral-500);
            --text-placeholder-subtle:    var(--neutral-300);
            --text-disabled:              var(--neutral-500);
            --text-primary-on-brand:      var(--color-white);
            --text-secondary-on-brand:    var(--brand-200);
            --text-tertiary-on-brand:     var(--brand-200);
            --text-quaternary-on-brand:   var(--brand-300);
            --text-brand-button:          var(--color-white);
            --text-brand-primary:         var(--brand-900);
            --text-brand-secondary:       var(--brand-700);
            --text-brand-secondary-hover: var(--brand-700);
            --text-brand-tertiary:        var(--brand-600);
            --text-brand-tertiary-alt:    var(--brand-600);
            --text-error-primary:         var(--error-600);
            --text-error-primary-hover:   var(--error-700);
            --text-success-primary:       var(--success-600);
            --text-success-secondary:     var(--success-700);
            --text-warning-primary:       var(--warning-600);
            --text-warning-secondary:     var(--warning-700);
            --text-info-primary:          var(--info-600);
        }

        [data-theme="dark"] {
            /* Shadows - dark mode */
            --shadow-2xs:   0 1px 2px rgb(0 0 0 / 0.3);
            --shadow-xs:    0 1px 2px rgb(0 0 0 / 0.4);
            --shadow-sm:    0 1px 3px rgb(0 0 0 / 0.4), 0 1px 2px rgb(0 0 0 / 0.3);
            --shadow-md:    0 4px 6px rgb(0 0 0 / 0.4), 0 2px 4px rgb(0 0 0 / 0.3);
            --shadow-lg:    0 10px 15px rgb(0 0 0 / 0.4), 0 4px 6px rgb(0 0 0 / 0.3);
            --shadow-xl:    0 20px 25px rgb(0 0 0 / 0.4), 0 8px 10px rgb(0 0 0 / 0.3);
            --shadow-2xl:   0 25px 50px rgb(0 0 0 / 0.5);
            --shadow-3xl:   0 35px 60px rgb(0 0 0 / 0.6);
            --shadow-inner: inset 0 2px 4px rgb(0 0 0 / 0.3);

            /* Background semantic tokens - dark theme */
            --bg-background:           var(--neutral-950);
            --bg-surface:              var(--neutral-900);
            --bg-card:                 var(--neutral-800);
            --bg-popover:              var(--neutral-800);
            --bg-overlay:              var(--neutral-900);
            --bg-neutral-muted:        var(--neutral-900);
            --bg-primary:              var(--neutral-950);
            --bg-primary-alt:          var(--neutral-900);
            --bg-primary-hover:        var(--neutral-900);
            --bg-primary-solid:        var(--neutral-100);
            --bg-secondary:            var(--neutral-900);
            --bg-secondary-hover:      var(--neutral-700);
            --bg-secondary-solid:      var(--neutral-400);
            --bg-tertiary:             var(--neutral-700);
            --bg-tertiary-hover:       var(--neutral-600);
            --bg-quaternary:           var(--neutral-600);
            --bg-muted:                var(--neutral-800);
            --bg-active:               var(--neutral-900);
            --bg-accent:               var(--neutral-700);
            --bg-transparent-hover:    var(--neutral-700);
            --bg-disabled:             var(--neutral-900);
            --bg-disabled-subtle:      var(--neutral-900);
            --bg-brand-primary:        var(--brand-500);
            --bg-brand-primary-alt:    var(--brand-800);
            --bg-brand-secondary:      var(--brand-800);
            --bg-brand-selected:       var(--brand-950);
            --bg-brand-hover:          var(--brand-700);
            --bg-brand-section:        var(--neutral-900);
            --bg-brand-section-subtle: var(--neutral-950);
            --bg-brand-solid:          var(--brand-500);
            --bg-brand-solid-hover:    var(--brand-400);
            --bg-brand-button:         var(--brand-300);
            --bg-brand-button-hover:   var(--brand-200);
            --bg-error-primary:        var(--error-950);
            --bg-error-secondary:      var(--error-900);
            --bg-error-solid:          var(--error-500);
            --bg-error-solid-hover:    var(--error-400);
            --bg-error-button:         var(--error-300);
            --bg-error-button-hover:   var(--error-200);
            --text-error-button:       var(--neutral-950);
            --bg-success-primary:      var(--success-950);
            --bg-success-secondary:    var(--success-900);
            --bg-success-solid:        var(--success-500);
            --bg-success-solid-hover:  var(--success-400);
            --bg-success-subtle:       var(--success-950);
            --bg-success-button:       var(--success-300);
            --bg-success-button-hover: var(--success-200);
            --text-success-button:     var(--neutral-950);
            --bg-warning-primary:      var(--warning-950);
            --bg-warning-secondary:    var(--warning-900);
            --bg-warning-solid:        var(--warning-500);
            --bg-warning-solid-hover:  var(--warning-400);
            --bg-warning-button:       var(--warning-300);
            --bg-warning-button-hover: var(--warning-200);
            --text-warning-button:     var(--neutral-950);
            --bg-info-primary:         var(--info-950);
            --bg-info-secondary:       var(--info-900);
            --bg-info-solid:           var(--info-500);
            --bg-info-solid-hover:     var(--info-400);
            --bg-info-button:          var(--info-300);
            --bg-info-button-hover:    var(--info-200);
            --text-info-button:        var(--neutral-950);

            /* Border semantic tokens - dark theme */
            --border-primary:           var(--neutral-600);
            --border-secondary:         var(--neutral-700);
            --border-tertiary:          var(--neutral-800);
            --border-input:             var(--neutral-700);
            --border-disabled:          var(--neutral-700);
            --border-disabled-subtle:   var(--neutral-800);
            --border-focus-ring:        var(--brand-500);
            --border-brand:             var(--brand-500);
            --border-brand-alt:         var(--brand-600);
            --border-brand-secondary:   var(--brand-800);
            --border-error:             var(--error-400);
            --border-error-secondary:   var(--error-600);
            --border-error-subtle:      var(--error-800);
            --border-success:           var(--success-400);
            --border-success-secondary: var(--success-600);
            --border-success-subtle:    var(--success-800);
            --border-warning:           var(--warning-400);
            --border-warning-secondary: var(--warning-600);
            --border-warning-subtle:    var(--warning-800);
            --border-info:              var(--info-400);
            --border-info-secondary:    var(--info-600);
            --border-info-subtle:       var(--info-800);

            /* Foreground semantic tokens - dark theme */
            --fg-brand-primary-alt:      var(--brand-400);
            --fg-brand-primary:          var(--brand-500);
            --fg-brand-secondary-alt:    var(--neutral-700);
            --fg-brand-secondary-hover:  var(--brand-400);
            --fg-brand-secondary:        var(--brand-500);
            --fg-disabled-subtle:        var(--neutral-700);
            --fg-disabled:               var(--neutral-600);
            --fg-error-primary:          var(--error-500);
            --fg-error-secondary:        var(--error-400);
            --fg-primary:                var(--neutral-100);
            --fg-quaternary-hover:       var(--neutral-500);
            --fg-quaternary:             var(--neutral-600);
            --fg-secondary-hover:        var(--neutral-100);
            --fg-secondary:              var(--neutral-200);
            --fg-success-primary:        var(--success-400);
            --fg-success-secondary:      var(--success-300);
            --fg-tertiary-hover:         var(--neutral-200);
            --fg-tertiary:               var(--neutral-400);
            --fg-warning-primary:        var(--warning-400);
            --fg-warning-secondary:      var(--warning-300);
            --fg-white:                  var(--color-white);

            /* Text semantic tokens - dark theme */
            --text-foreground:           var(--text-secondary);
            --text-primary:              var(--neutral-100);
            --text-secondary:            var(--neutral-300);
            --text-tertiary:             var(--neutral-500);
            --text-quaternary:           var(--neutral-500);
            --text-white:                var(--color-white);
            --text-secondary-hover:      var(--neutral-100);
            --text-tertiary-hover:       var(--neutral-200);
            --text-card-foreground:      var(--neutral-100);
            --text-popover-foreground:   var(--neutral-100);
            --text-muted-foreground:     var(--neutral-400);
            --text-accent-foreground:    var(--neutral-100);
            --text-secondary-foreground: var(--neutral-100);
            --text-placeholder:          var(--neutral-500);
            --text-placeholder-subtle:   var(--neutral-700);
            --text-disabled:             var(--neutral-600);
            --text-primary-on-brand:     var(--color-white);
            --text-secondary-on-brand:   var(--neutral-200);
            --text-tertiary-on-brand:    var(--neutral-400);
            --text-quaternary-on-brand:  var(--brand-200);
            --text-brand-button:         var(--neutral-950);
            --text-brand-primary:        var(--brand-200);
            --text-brand-secondary:      var(--brand-500);
            --text-brand-secondary-hover:var(--brand-400);
            --text-brand-tertiary:       var(--brand-500);
            --text-brand-tertiary-alt:   var(--brand-400);
            --text-error-primary:        var(--error-400);
            --text-error-primary-hover:  var(--error-200);
            --text-success-primary:      var(--success-400);
            --text-success-secondary:    var(--success-300);
            --text-warning-primary:      var(--warning-400);
            --text-warning-secondary:    var(--warning-300);
            --text-info-primary:         var(--info-400);
        }

        ::selection {
            background-color: var(--accent-300);
        }

        [data-theme="dark"] ::selection {
            background-color: var(--accent-800);
        }

        """;
}

public static class State
{
    public const string Focusable = "focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-focus-ring/30 focus-visible:ring-offset-2 ring-offset-primary";
    public const string Disabled = "disabled:cursor-not-allowed disabled:opacity-50";
    public const string Pressable = "active:scale-[.98] transition-transform";
    public const string Loading = "opacity-70 cursor-wait";
    public const string Selected = "data-[state=selected]:bg-active data-[state=selected]:text-primary";
    public const string Checked = "data-[state=checked]:bg-brand-solid data-[state=checked]:text-primary-on-brand";
    public const string Invalid = "border-error focus-visible:ring-error/30";
    public const string Readonly = "read-only:bg-tertiary read-only:cursor-default read-only:focus-visible:ring-0";
    public const string Indeterminate = "data-[state=indeterminate]:bg-tertiary data-[state=indeterminate]:after:absolute data-[state=indeterminate]:after:content-[''] data-[state=indeterminate]:after:h-0.5 data-[state=indeterminate]:after:w-2/3 data-[state=indeterminate]:after:bg-current";
    public const string Validating = "data-[validating]:opacity-70 data-[validating]:cursor-wait data-[validating]:animate-pulse";
    public const string Empty = "data-[empty]:text-tertiary data-[empty]:italic";
    public const string Pending = "data-[pending]:opacity-70 data-[pending]:pointer-events-none";
    public const string Success = "data-[success]:border-success data-[success]:focus-visible:ring-success";
    public const string Warning = "data-[warning]:border-warning data-[warning]:focus-visible:ring-warning";
}

public static class Interaction
{
    public const string HoverLift = "transition-transform duration-200 hover:-translate-y-0.5 motion-reduce:hover:translate-y-0";
    public const string HoverGlow = "transition-shadow duration-200 hover:shadow-md motion-reduce:transition-none";
    public const string HoverCard = $"{HoverLift} {HoverGlow}";
}

public static class ImageCard
{
    public const string Root = "relative overflow-hidden rounded-lg cursor-pointer group";
    public const string Image = "w-full h-full object-cover transition-transform duration-300";

    public static class Hover
    {
        public const string Zoom = "group-hover:scale-110";
        public const string Dim = "group-hover:brightness-75";
    }

    public static class Overlay
    {
        public const string Dim = "absolute inset-0 bg-black/0 group-hover:bg-black/40 transition-colors duration-300";
        public const string Reveal = "absolute inset-x-0 bottom-0 translate-y-full group-hover:translate-y-0 transition-transform duration-300 bg-gradient-to-t from-black/80 to-transparent p-4";
        public const string Center = "absolute inset-0 bg-black/0 group-hover:bg-black/60 transition-colors duration-300 flex items-center justify-center opacity-0 group-hover:opacity-100";
    }

    public const string Title = "text-white text-base font-semibold";
    public const string Caption = "text-white/80 text-sm";
}

public static class ZIndex
{
    public const string Dropdown = "z-40";
    public const string Sticky = "z-40";
    public const string Modal = "z-50";
    public const string Overlay = "z-50";
    public const string Popover = "z-[80]";
    public const string Tooltip = "z-[90]";
    public const string Toast = "z-[100]";
}

public static class Tokens
{
    public static class Opacity
    {
        public const string O5 = "/5";
        public const string O10 = "/10";
        public const string O15 = "/15";
        public const string O20 = "/20";
        public const string O25 = "/25";
        public const string O30 = "/30";
        public const string O40 = "/40";
        public const string O50 = "/50";
        public const string GlassSm = "/[0.04]";
        public const string GlassMd = "/10";
        public const string GlassLg = "/40";
    }

    public static class Blur
    {
        public const string Sm = "backdrop-blur-sm";
        public const string Md = "backdrop-blur-md";
        public const string Lg = "backdrop-blur-lg";
    }

    public static class Width
    {
        public const string Popover = "w-72";
        public const string Dialog = "max-w-lg";
        public const string DialogSm = "max-w-sm";
        public const string DialogMd = "max-w-md";
        public const string DialogLg = "max-w-lg";
        public const string DialogXl = "max-w-xl";
        public const string Toast = "max-w-[420px]";
        public const string Sheet = "w-full sm:max-w-sm";
        public const string Drawer = "max-w-sm";
    }

    public static class FocusRing
    {
        public const string Default = "ring-2 ring-ring ring-offset-2 ring-offset-background";
        public const string Subtle = "ring-1 ring-ring/50 ring-offset-2 ring-offset-background";
        public const string Strong = "ring-2 ring-ring ring-offset-4 ring-offset-background";
    }

    public static class Radius
    {
        public const string None = "rounded-none";
        public const string Sm = "rounded-sm";
        public const string Md = "rounded-md";
        public const string Lg = "rounded-lg";
        public const string Xl = "rounded-xl";
        public const string Xl2 = "rounded-2xl";
        public const string Full = "rounded-full";
    }

    public static class Duration
    {
        public const string Instant = "duration-0";
        public const string Fast = "duration-150";
        public const string Normal = "duration-200";
        public const string Slow = "duration-300";
        public const string Slower = "duration-500";
    }

    public static class Shadow
    {
        public const string None = "shadow-none";
        public const string Sm = "shadow-sm";
        public const string Md = "shadow-md";
        public const string Lg = "shadow-lg";
        public const string Xl = "shadow-xl";
        public const string Xl2 = "shadow-2xl";
    }
}

public static class Tone
{
    public const string Solid = "border-0 bg-brand-solid-fixed text-white hover:bg-brand-solid-fixed-hover";
    public const string Primary = "border-0 bg-brand-button text-brand-button hover:bg-brand-button-hover";
    public const string Neutral = "border-0 bg-tertiary text-primary hover:bg-tertiary-hover";
    public const string Muted = "border-0 bg-quaternary text-muted-foreground hover:bg-secondary-hover";
    public const string Subtle = "border-0 bg-muted text-tertiary";
    public const string Error = "border-0 bg-error-button   text-error-button   hover:bg-error-button-hover";
    public const string Success = "border-0 bg-success-button text-success-button hover:bg-success-button-hover";
    public const string Warning = "border-0 bg-warning-button text-warning-button hover:bg-warning-button-hover";
    public const string Info = "border-0 bg-info-button    text-info-button    hover:bg-info-button-hover";
    public const string Ghost = "border-0 bg-transparent text-primary hover:bg-transparent-hover";
    public const string Outline = "border border-input bg-transparent text-primary hover:bg-transparent-hover";
    public const string Link = "border-0 bg-transparent text-brand-primary underline-offset-4 hover:underline";
}

public static class Text
{
    public const string Display = "block font-display text-5xl font-bold tracking-tight text-primary";
    public const string DisplaySm = "block font-display text-4xl font-semibold tracking-tight text-primary";
    public const string H1 = "block font-display text-3xl font-semibold tracking-tight text-primary";
    public const string H2 = "block font-display text-2xl font-semibold tracking-tight text-primary";
    public const string H3 = "block font-body text-xl font-semibold text-primary";
    public const string H4 = "block font-body text-base font-semibold text-primary";

    public const string Body = "block font-body text-base leading-relaxed text-secondary";
    public const string BodySm = "block font-body text-sm leading-relaxed text-secondary";
    public const string BodyStrong = "block font-body text-base font-medium leading-relaxed text-primary";
    public const string Label = "font-body text-sm font-medium leading-none text-primary";
    public const string Caption = "block font-body text-xs text-quaternary";
    public const string Muted = "font-body text-sm text-quaternary";
    public const string Small = "font-body text-xs text-secondary";
    public const string Link = "font-body text-sm text-primary hover:underline cursor-pointer";

    public const string Overline = "block font-body text-xs font-semibold uppercase tracking-widest text-quaternary";

    public const string Numeric = "block font-display text-2xl font-semibold tabular-nums tracking-tight text-primary";
    public const string Tabular = "font-mono text-sm tabular-nums text-primary";

    public const string Code = "font-mono text-sm text-primary bg-quaternary px-1.5 py-0.5 rounded";
}

public static class Layout
{
    public const string Page = "mx-auto flex max-w-5xl flex-col gap-6 p-6";
    public const string Section = "flex flex-col gap-4";
    public const string SectionHeader = "flex items-center justify-between gap-2";
    public const string SectionBody = "flex flex-col gap-3";

    public static class Row
    {
        public const string Xs = "flex flex-row items-center gap-1";
        public const string Sm = "flex flex-row items-center gap-2";
        public const string Md = "flex flex-row items-center gap-3";
        public const string Lg = "flex flex-row items-center gap-4";
        public const string Xl = "flex flex-row items-center gap-6";
        public const string Default = Sm;
        public const string InlineCenter = "flex items-center gap-2";
        public const string SpaceBetween = "flex items-center justify-between";
    }

    public static class Column
    {
        public const string Xs = "flex flex-col gap-1";
        public const string Sm = "flex flex-col gap-2";
        public const string Md = "flex flex-col gap-3";
        public const string Lg = "flex flex-col gap-4";
        public const string Xl = "flex flex-col gap-6";
        public const string Default = Sm;
        public const string Center = "flex flex-col items-center gap-2";
    }

    public static class Grid
    {
        public const string Cols2 = "grid grid-cols-2 gap-3";
        public const string Cols3 = "grid grid-cols-3 gap-3";
        public const string Cols4 = "grid grid-cols-4 gap-3";
    }

    public static class Split
    {
        public const string Root = "flex flex-row min-h-0";
        public const string Gapped = "flex flex-row gap-2 min-h-0";
        public const string SidebarSm = "w-48 shrink-0 flex flex-col";
        public const string Sidebar = "w-56 shrink-0 flex flex-col";
        public const string SidebarLg = "w-64 shrink-0 flex flex-col";
        public const string Main = "flex-1 min-w-0 flex flex-col";
        public const string Detail = "w-72 shrink-0 flex flex-col";
        public const string DetailLg = "w-96 shrink-0 flex flex-col";
    }

    public const string RowWrap = "flex flex-wrap items-center gap-3";
    public const string Center = "flex items-center justify-center";
    public const string Stretch = "w-full h-full";
}

public static class ResizableSplit
{
    public const string Root = "min-h-0 min-w-0";
    public const string Handle = "shrink-0 w-1.5 h-full bg-secondary hover:bg-brand-solid transition-colors cursor-col-resize";
    public const string HandleVertical = "shrink-0 h-1.5 w-full bg-secondary hover:bg-brand-solid transition-colors cursor-row-resize";
    public const string FirstPane = "shrink-0 h-full overflow-hidden";
    public const string FirstPaneVertical = "shrink-0 w-full overflow-hidden";
    public const string SecondPane = "flex-1 min-w-0 h-full overflow-hidden";
    public const string SecondPaneVertical = "flex-1 min-h-0 w-full overflow-hidden";
}

public static class Page
{
    public const string Base = "min-h-screen bg-background text-secondary";

    // Decorative tri-color radial gradient backdrop — purple/cyan/pink.
    // Marketing-y by default. Use Page.Showcase explicitly when you want
    // this look; Page.Default leaves the chosen brand background visible.
    public const string Showcase = "bg-[radial-gradient(ellipse_at_top_left,rgba(124,111,249,0.15)_0%,transparent_45%),radial-gradient(ellipse_at_top_right,rgba(95,214,225,0.15)_0%,transparent_50%),radial-gradient(ellipse_at_bottom,rgba(255,111,183,0.12)_0%,transparent_55%)]";

    public const string Default = Base;
    public const string Plain = Base;

    /// <summary>Backwards-compatible alias for the tri-color decorative
    /// overlay. New code should prefer Showcase for clarity.</summary>
    public const string Gradient = $"{Base} {Showcase}";
}

public static class Icon
{
    // Flat size constants — matches the shape every other Crosswind
    // component class uses (Button.PrimaryMd, Input.DefaultSm). No
    // nested Size class to avoid the `Icon.Size.Sm` indirection.
    public const string Xs = "w-4 h-4 shrink-0";
    public const string Sm = "w-5 h-5 shrink-0";
    public const string Md = "w-6 h-6 shrink-0";
    public const string Lg = "w-8 h-8 shrink-0";

    public const string Default = Sm;
    public const string Spinner = "inline-block animate-spin rounded-full border-2 border-muted-foreground/40 border-t-muted-foreground h-4 w-4";
    public const string SpinnerSm = "inline-block animate-spin rounded-full border-2 border-muted-foreground/40 border-t-muted-foreground h-3 w-3";
    public const string SpinnerLg = "inline-block animate-spin rounded-full border-2 border-muted-foreground/40 border-t-muted-foreground h-5 w-5";
}

public static class Separator
{
    public const string Base = "shrink-0 bg-quaternary";

    public static class Orientation
    {
        public const string Horizontal = "h-[1px] w-full";
        public const string Vertical = "w-[1px] h-full";
    }

    public static class Variant
    {
        public const string Default = "bg-quaternary";
        public const string Subtle = "bg-tertiary";
        public const string Strong = "bg-secondary-solid/20";
    }

    public const string Horizontal = $"{Base} {Orientation.Horizontal}";
    public const string Vertical = $"{Base} {Orientation.Vertical}";
}

public static class OnSurface
{
    public static class Default
    {
        public const string Text = "text-secondary";
        public const string Muted = "text-quaternary";
        public const string Caption = "text-quaternary";
        public const string Subtle = "text-quaternary/80";
    }

    public static class Card
    {
        public const string Text = "text-card-foreground";
        public const string Muted = "text-quaternary";
        public const string Caption = "text-quaternary";
        public const string Subtle = "text-quaternary/80";
    }

    public static class Popover
    {
        public const string Text = "text-popover-foreground";
        public const string Muted = "text-quaternary";
        public const string Caption = "text-quaternary";
        public const string Subtle = "text-quaternary/80";
    }
}

public static class Button
{
    public const string Base = $"inline-flex items-center justify-center whitespace-nowrap rounded-md text-sm font-medium ring-offset-background transition-colors cursor-pointer select-none {State.Focusable} disabled:pointer-events-none disabled:opacity-50";

    private static class Variant
    {
        public const string Solid = Tone.Solid;
        public const string Primary = Tone.Primary;
        public const string Neutral = Tone.Neutral;
        public const string Outline = Tone.Outline;
        public const string Ghost = Tone.Ghost;
        public const string Error = Tone.Error;
        public const string Success = Tone.Success;
        public const string Warning = Tone.Warning;
        public const string Info = Tone.Info;
        public const string Link = Tone.Link;
    }

    public static class Size
    {
        public const string Sm = "h-9 px-3";
        public const string Md = "h-10 px-4";
        public const string Lg = "h-11 px-5";
    }

    // Icon-only button — square Md-height shape that matches every
    // standard size (h-9 = Sm, h-10 = Md, h-11 = Lg). Top-level so
    // generated code reads `view.Button([Button.GhostMd, Button.Icon])`
    // following the shadcn `<Button size="icon">` convention. Was
    // `Button.Size.Icon` historically; flattened for consistency with
    // the rest of the Crosswind component classes.
    public const string Icon = "h-10 w-10";

    public const string IconLeft = "gap-2";
    public const string IconRight = "gap-2 flex-row-reverse";

    public const string SolidSm = $"{Base} {Variant.Solid} {Size.Sm} {State.Pressable}";
    public const string SolidMd = $"{Base} {Variant.Solid} {Size.Md} {State.Pressable}";
    public const string SolidLg = $"{Base} {Variant.Solid} {Size.Lg} {State.Pressable}";
    public const string PrimarySm = $"{Base} {Variant.Primary} {Size.Sm} {State.Pressable}";
    public const string PrimaryMd = $"{Base} {Variant.Primary} {Size.Md} {State.Pressable}";
    public const string PrimaryLg = $"{Base} {Variant.Primary} {Size.Lg} {State.Pressable}";
    public const string Default = PrimaryMd;
    // Default-sized aliases — `Button.Default` is `PrimaryMd`, so the
    // sized form mirrors the size suffix on Primary. Generated code
    // commonly reaches for `Button.DefaultSm` / `Button.DefaultLg`
    // following the same pattern Input uses (Input.Default,
    // Input.DefaultSm, Input.DefaultLg).
    public const string DefaultSm = PrimarySm;
    public const string DefaultLg = PrimaryLg;
    public const string NeutralSm = $"{Base} {Variant.Neutral} {Size.Sm} {State.Pressable}";
    public const string NeutralMd = $"{Base} {Variant.Neutral} {Size.Md} {State.Pressable}";
    public const string NeutralLg = $"{Base} {Variant.Neutral} {Size.Lg} {State.Pressable}";
    // Secondary aliases — shadcn / Tailwind-tutorial convention. A
    // secondary action is visually subdued vs the primary CTA;
    // map to Neutral (the existing tone for that role). The canonical
    // names are NeutralSm/Md/Lg; SecondarySm/Md/Lg here are intuitive
    // forms generated code reaches for first.
    public const string SecondarySm = NeutralSm;
    public const string SecondaryMd = NeutralMd;
    public const string SecondaryLg = NeutralLg;
    public const string OutlineSm = $"{Base} {Variant.Outline} {Size.Sm} {State.Pressable}";
    public const string OutlineMd = $"{Base} {Variant.Outline} {Size.Md} {State.Pressable}";
    public const string OutlineLg = $"{Base} {Variant.Outline} {Size.Lg} {State.Pressable}";
    public const string GhostSm = $"{Base} {Variant.Ghost} {Size.Sm} {State.Pressable}";
    public const string GhostMd = $"{Base} {Variant.Ghost} {Size.Md} {State.Pressable}";
    public const string GhostLg = $"{Base} {Variant.Ghost} {Size.Lg} {State.Pressable}";
    public const string ErrorSm = $"{Base} {Variant.Error} {Size.Sm} {State.Pressable}";
    public const string ErrorMd = $"{Base} {Variant.Error} {Size.Md} {State.Pressable}";
    public const string ErrorLg = $"{Base} {Variant.Error} {Size.Lg} {State.Pressable}";
    public const string SuccessSm = $"{Base} {Variant.Success} {Size.Sm} {State.Pressable}";
    public const string SuccessMd = $"{Base} {Variant.Success} {Size.Md} {State.Pressable}";
    public const string SuccessLg = $"{Base} {Variant.Success} {Size.Lg} {State.Pressable}";
    public const string WarningSm = $"{Base} {Variant.Warning} {Size.Sm} {State.Pressable}";
    public const string WarningMd = $"{Base} {Variant.Warning} {Size.Md} {State.Pressable}";
    public const string WarningLg = $"{Base} {Variant.Warning} {Size.Lg} {State.Pressable}";
    public const string InfoSm = $"{Base} {Variant.Info} {Size.Sm} {State.Pressable}";
    public const string InfoMd = $"{Base} {Variant.Info} {Size.Md} {State.Pressable}";
    public const string InfoLg = $"{Base} {Variant.Info} {Size.Lg} {State.Pressable}";
    public const string LinkSm = $"{Base} {Variant.Link} {Size.Sm}";
    public const string LinkMd = $"{Base} {Variant.Link} {Size.Md}";
    public const string LinkLg = $"{Base} {Variant.Link} {Size.Lg}";
}

public static class Input
{
    public const string Base = $"flex w-full rounded-md border bg-background text-secondary transition-colors ring-offset-background placeholder:text-quaternary cursor-text {State.Focusable} focus-visible:ring-offset-0 {State.Disabled} file:border-0 file:bg-transparent file:text-sm file:font-medium";

    private static class Size
    {
        public const string Sm = "h-9 px-2 text-xs";
        public const string Md = "h-10 px-3 text-sm";
        public const string Lg = "h-11 px-4 text-base";
    }

    private static class Variant
    {
        public const string Default = "border-secondary";
        public const string Success = "border-success focus-visible:ring-success/30";
        public const string Warning = "border-warning focus-visible:ring-warning/30";
        public const string Error = "border-error focus-visible:ring-error/30";
    }

    public const string Default = $"{Base} {Variant.Default} {Size.Md}";
    public const string DefaultSm = $"{Base} {Variant.Default} {Size.Sm}";
    public const string DefaultLg = $"{Base} {Variant.Default} {Size.Lg}";
    public const string Invalid = $"{Default} {State.Invalid}";
    public const string InvalidSm = $"{DefaultSm} {State.Invalid}";
    public const string InvalidLg = $"{DefaultLg} {State.Invalid}";
    public const string Success = $"{Base} {Variant.Success} {Size.Md}";
    public const string SuccessSm = $"{Base} {Variant.Success} {Size.Sm}";
    public const string SuccessLg = $"{Base} {Variant.Success} {Size.Lg}";
    public const string Warning = $"{Base} {Variant.Warning} {Size.Md}";
    public const string WarningSm = $"{Base} {Variant.Warning} {Size.Sm}";
    public const string WarningLg = $"{Base} {Variant.Warning} {Size.Lg}";
    public const string Error = $"{Base} {Variant.Error} {Size.Md}";
    public const string ErrorSm = $"{Base} {Variant.Error} {Size.Sm}";
    public const string ErrorLg = $"{Base} {Variant.Error} {Size.Lg}";
    public const string Ghost = $"{Base} bg-transparent border-transparent {Size.Md}";
    public const string GhostSm = $"{Base} bg-transparent border-transparent {Size.Sm}";
    public const string GhostLg = $"{Base} bg-transparent border-transparent {Size.Lg}";

    public static class Password
    {
        public const string Wrapper = "relative";
        public const string Input = "pr-10";
        public const string Toggle = "absolute right-2 top-1/2 -translate-y-1/2 cursor-pointer text-quaternary hover:text-secondary transition-colors";
    }
}

public static class Textarea
{
    public const string Base = $"w-full rounded-md border bg-background text-secondary transition-colors ring-offset-background placeholder:text-quaternary cursor-text {State.Focusable} focus-visible:ring-offset-0 {State.Disabled}";

    private static class Size
    {
        public const string Sm = "min-h-[60px] px-2 py-1.5 text-xs";
        public const string Md = "min-h-[80px] px-3 py-2 text-sm";
        public const string Lg = "min-h-[120px] px-4 py-3 text-base";
    }

    private static class Variant
    {
        public const string Default = "border-secondary";
        public const string Success = "border-success focus-visible:ring-success/30";
        public const string Warning = "border-warning focus-visible:ring-warning/30";
        public const string Error = "border-error focus-visible:ring-error/30";
    }

    public const string Default = $"{Base} {Variant.Default} {Size.Md}";
    public const string DefaultSm = $"{Base} {Variant.Default} {Size.Sm}";
    public const string DefaultLg = $"{Base} {Variant.Default} {Size.Lg}";
    public const string Invalid = $"{Default} {State.Invalid}";
}

public static class Card
{
    public const string Base = "rounded-lg border border-secondary bg-card text-card-foreground";

    private static class Variant
    {
        public const string Default = "";
        public const string Subtle = Tokens.Shadow.Sm;
        public const string Elevated = Tokens.Shadow.Md;
        public const string Strong = Tokens.Shadow.Lg;
        public const string Outline = $"{Tokens.Shadow.None} border-2";
        public const string Flat = $"{Tokens.Shadow.None} border-transparent";
        public const string Ghost = $"{Tokens.Shadow.None} border-transparent bg-transparent";
        public const string Interactive = $"{Tokens.Shadow.Sm} hover:shadow-md hover:border-primary/50 transition-all cursor-pointer";
        public const string InteractiveFill = "hover:bg-secondary transition-colors cursor-pointer";
        public const string Selected = $"bg-brand-selected border-brand {Tokens.Shadow.Sm} cursor-pointer transition-all";
        public const string Glass = $"bg-white/10 dark:bg-black/20 backdrop-blur-md border border-white/20 {Tokens.Shadow.Sm}";
        public const string GlassSubtle = "bg-white/5 dark:bg-black/10 backdrop-blur-sm border border-white/10";
    }

    public const string Default = Base;
    public const string Subtle = $"{Base} {Variant.Subtle}";
    public const string Elevated = $"{Base} {Variant.Elevated}";
    public const string Strong = $"{Base} {Variant.Strong}";
    public const string Outline = $"{Base} {Variant.Outline}";
    public const string Flat = $"{Base} {Variant.Flat}";
    public const string Ghost = $"{Base} {Variant.Ghost}";
    public const string Interactive = $"{Base} {Variant.Interactive}";
    public const string InteractiveFill = $"{Base} {Variant.InteractiveFill}";
    public const string Selected = $"{Base} {Variant.Selected}";
    public const string Glass = $"{Base} {Variant.Glass}";
    public const string GlassSubtle = $"{Base} {Variant.GlassSubtle}";
    public const string Header = "flex flex-col gap-1.5 p-6";
    public const string Content = "p-6 pt-0";
    public const string Footer = "flex items-center gap-2 p-6 pt-0";
    public const string HeaderRow = "flex justify-between items-center mb-2";
    public const string Title = "text-2xl font-semibold leading-none tracking-tight text-card-foreground";
    public const string Description = "text-sm text-muted-foreground";
}

public static class EmptyState
{
    public const string Root = "flex flex-col items-center justify-center text-center gap-3 py-12 px-6";
    public const string RootSm = "flex flex-col items-center justify-center text-center gap-2 py-6 px-4";
    public const string RootFull = "flex flex-col items-center justify-center text-center gap-3 flex-1 min-h-64";
    public const string IconWrap = "w-16 h-16 rounded-2xl bg-secondary flex items-center justify-center mb-1";
    public const string IconWrapSm = "w-10 h-10 rounded-xl bg-secondary flex items-center justify-center mb-1";
    public const string IconSize = "w-8 h-8 text-tertiary";
    public const string IconSizeSm = "w-5 h-5 text-tertiary";
    public const string IllustrationWrap = "w-40 h-40 mb-1";
    public const string IllustrationWrapSm = "w-24 h-24 mb-1";
    public const string IllustrationSize = "w-full h-full object-contain";
    public const string Title = "block font-display text-base font-semibold text-primary";
    public const string Description = "block font-body text-sm text-tertiary max-w-xs";
    public const string Actions = "flex items-center gap-2 mt-1";
}

public static class StatCard
{
    public const string Root = $"{Card.Default} p-5";
    public const string Header = "flex items-start justify-between mb-4";

    private const string IconBoxBase = "w-12 h-12 rounded-lg flex items-center justify-center shrink-0";
    public const string IconBox = $"{IconBoxBase} bg-secondary text-secondary";
    public const string IconBoxBrand = $"{IconBoxBase} bg-brand-primary text-brand-primary";
    public const string IconBoxSuccess = $"{IconBoxBase} bg-success-primary text-success-primary";
    public const string IconBoxWarning = $"{IconBoxBase} bg-warning-primary text-warning-primary";
    public const string IconBoxError = $"{IconBoxBase} bg-error-primary text-error-primary";
    public const string IconBoxInfo = $"{IconBoxBase} bg-info-primary text-info-primary";
    public const string IconSize = "w-6 h-6";
    public const string Label = "block font-body text-sm font-medium text-tertiary";
    public const string ValueRow = "flex items-center gap-4 mt-1 flex-wrap";
    public const string Value = "block font-display text-3xl font-bold tabular-nums tracking-tight text-primary";
    public const string Trend = "flex items-center gap-1 text-sm font-medium";
    public const string TrendIcon = "w-4 h-4 shrink-0";
    public const string TrendValue = "tabular-nums font-semibold";
    public const string TrendLabel = "font-body text-sm text-tertiary font-normal";

    public static class TrendVariant
    {
        public const string Positive = "text-success-primary";
        public const string Negative = "text-error-primary";
        public const string Neutral = "text-tertiary";
    }
}

public static class NavPanel
{
    public const string Base = "flex flex-col gap-0.5 p-1.5";
    public const string Filled = $"{Base} bg-surface";
    public const string Border = $"{Base} border border-secondary rounded-lg";
    public const string Ghost = $"{Base} bg-transparent";
    public const string Divided = $"{Base} bg-transparent border-r border-secondary";
}

public static class NavSection
{
    public const string Root = "flex flex-col gap-0.5";
    public const string Label = "font-body text-xs font-semibold uppercase tracking-widest text-quaternary px-3 pt-4 pb-1";
    public const string Divider = "h-px bg-secondary mx-3 my-2";
}

public static class NavItem
{
    private const string Base = "flex items-center gap-3 w-full font-body font-medium transition-colors cursor-pointer select-none";

    public const string Sm = $"{Base} px-2.5 py-1 text-xs rounded-sm";
    public const string Md = $"{Base} px-3 py-2 text-sm rounded-md";
    public const string Lg = $"{Base} px-3 py-2.5 text-base rounded-md";

    public const string Default = "text-secondary hover:bg-secondary hover:text-primary";
    public const string Subtle = "text-secondary hover:bg-tertiary hover:text-primary";
    public const string Active = "bg-secondary text-primary font-semibold";
    public const string ActiveSubtle = "bg-quaternary text-primary font-semibold";
    public const string ActiveBrand = "bg-brand-primary text-brand-primary";
    public const string ActiveAccent = "rounded-none border-l-2 border-brand-solid bg-brand-primary/40 text-brand-primary";
    public const string Icon = "w-4 h-4 shrink-0";
    public const string Label = "flex-1 truncate";
    public const string Count = "ml-auto";
}

public static class Badge
{
    public const string Base = "inline-flex items-center rounded-full font-semibold transition-colors";
    public const string IconLeft = "gap-1.5";
    public const string IconRight = "gap-1.5 flex-row-reverse";

    private static class Size
    {
        public const string Sm = "h-[22px] px-2 text-xs";
        public const string Md = "h-[24px] px-2.5 text-sm";
        public const string Lg = "h-[28px] px-3 text-sm";
    }

    private static class Variant
    {
        public static class Neutral
        {
            public const string Grey = "border border-transparent bg-secondary text-secondary";
            public const string Brand = "border border-transparent bg-brand-secondary text-brand-primary";
            public const string Error = "border border-transparent bg-error-primary text-error-primary";
            public const string Success = "border border-transparent bg-success-primary text-success-primary";
            public const string Warning = "border border-transparent bg-warning-primary text-warning-primary";
            public const string Info = "border border-transparent bg-info-solid/10 text-info-primary";
        }

        public static class Outline
        {
            public const string Grey = "border border-secondary bg-secondary text-secondary";
            public const string Brand = "border border-brand bg-brand-secondary text-brand-primary";
            public const string Error = "border border-error bg-error-primary text-error-primary";
            public const string Success = "border border-success bg-success-primary text-success-primary";
            public const string Warning = "border border-warning bg-warning-primary text-warning-primary";
            public const string Info = "border border-info bg-info-solid/10 text-info-primary";
        }
    }

    public const string GreySm = $"{Base} {Size.Sm} {Variant.Neutral.Grey}";
    public const string GreyMd = $"{Base} {Size.Md} {Variant.Neutral.Grey}";
    public const string GreyLg = $"{Base} {Size.Lg} {Variant.Neutral.Grey}";
    public const string Grey = GreyMd;

    public const string BrandSm = $"{Base} {Size.Sm} {Variant.Neutral.Brand}";
    public const string BrandMd = $"{Base} {Size.Md} {Variant.Neutral.Brand}";
    public const string BrandLg = $"{Base} {Size.Lg} {Variant.Neutral.Brand}";
    public const string Brand = BrandMd;

    public const string ErrorSm = $"{Base} {Size.Sm} {Variant.Neutral.Error}";
    public const string ErrorMd = $"{Base} {Size.Md} {Variant.Neutral.Error}";
    public const string ErrorLg = $"{Base} {Size.Lg} {Variant.Neutral.Error}";
    public const string Error = ErrorMd;

    public const string SuccessSm = $"{Base} {Size.Sm} {Variant.Neutral.Success}";
    public const string SuccessMd = $"{Base} {Size.Md} {Variant.Neutral.Success}";
    public const string SuccessLg = $"{Base} {Size.Lg} {Variant.Neutral.Success}";
    public const string Success = SuccessMd;

    public const string WarningSm = $"{Base} {Size.Sm} {Variant.Neutral.Warning}";
    public const string WarningMd = $"{Base} {Size.Md} {Variant.Neutral.Warning}";
    public const string WarningLg = $"{Base} {Size.Lg} {Variant.Neutral.Warning}";
    public const string Warning = WarningMd;

    public const string InfoSm = $"{Base} {Size.Sm} {Variant.Neutral.Info}";
    public const string InfoMd = $"{Base} {Size.Md} {Variant.Neutral.Info}";
    public const string InfoLg = $"{Base} {Size.Lg} {Variant.Neutral.Info}";
    public const string Info = InfoMd;

    public const string OutlineGreySm = $"{Base} {Size.Sm} {Variant.Outline.Grey}";
    public const string OutlineGreyMd = $"{Base} {Size.Md} {Variant.Outline.Grey}";
    public const string OutlineGreyLg = $"{Base} {Size.Lg} {Variant.Outline.Grey}";
    public const string OutlineGrey = OutlineGreyMd;

    public const string OutlineBrandSm = $"{Base} {Size.Sm} {Variant.Outline.Brand}";
    public const string OutlineBrandMd = $"{Base} {Size.Md} {Variant.Outline.Brand}";
    public const string OutlineBrandLg = $"{Base} {Size.Lg} {Variant.Outline.Brand}";
    public const string OutlineBrand = OutlineBrandMd;

    public const string OutlineErrorSm = $"{Base} {Size.Sm} {Variant.Outline.Error}";
    public const string OutlineErrorMd = $"{Base} {Size.Md} {Variant.Outline.Error}";
    public const string OutlineErrorLg = $"{Base} {Size.Lg} {Variant.Outline.Error}";
    public const string OutlineError = OutlineErrorMd;

    public const string OutlineSuccessSm = $"{Base} {Size.Sm} {Variant.Outline.Success}";
    public const string OutlineSuccessMd = $"{Base} {Size.Md} {Variant.Outline.Success}";
    public const string OutlineSuccessLg = $"{Base} {Size.Lg} {Variant.Outline.Success}";
    public const string OutlineSuccess = OutlineSuccessMd;

    public const string OutlineWarningSm = $"{Base} {Size.Sm} {Variant.Outline.Warning}";
    public const string OutlineWarningMd = $"{Base} {Size.Md} {Variant.Outline.Warning}";
    public const string OutlineWarningLg = $"{Base} {Size.Lg} {Variant.Outline.Warning}";
    public const string OutlineWarning = OutlineWarningMd;

    public const string OutlineInfoSm = $"{Base} {Size.Sm} {Variant.Outline.Info}";
    public const string OutlineInfoMd = $"{Base} {Size.Md} {Variant.Outline.Info}";
    public const string OutlineInfoLg = $"{Base} {Size.Lg} {Variant.Outline.Info}";
    public const string OutlineInfo = OutlineInfoMd;

    public const string Default = Grey;
    public const string DefaultSm = GreySm;
    public const string DefaultMd = GreyMd;
    public const string DefaultLg = GreyLg;
}

public static class Dialog
{
    public const string Overlay = "fixed inset-0 z-50 bg-black/70 backdrop-blur-sm";
    public const string Content = "fixed left-1/2 top-1/2 z-50 w-full max-w-lg -translate-x-1/2 -translate-y-1/2 rounded-lg border border-secondary bg-popover text-popover-foreground shadow-lg p-6 font-body";
    public const string Header = "flex flex-col gap-2 text-center sm:text-left";
    public const string Title = "text-lg font-semibold tracking-tight";
    public const string Description = "text-sm text-quaternary";
    public const string Footer = "mt-6 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end";
    public const string CloseButton = $"absolute right-4 top-4 rounded-sm opacity-70 ring-offset-background transition-opacity hover:opacity-100 {State.Focusable} disabled:pointer-events-none";
}

public static class DropdownMenu
{
    public const string Content = $"{ZIndex.Popover} min-w-[8rem] overflow-hidden rounded-md border border-secondary bg-popover text-popover-foreground shadow-md";
    public const string Label = "px-2 py-1.5 text-sm font-semibold";
    public const string Separator = "h-px bg-quaternary";
    public const string Group = "p-1";
    public const string Item = "relative flex cursor-default select-none items-center gap-2 rounded-sm px-2 py-1.5 text-sm outline-none [&_svg]:size-3.5 [&_svg]:shrink-0 transition-colors focus:bg-accent focus:text-accent-foreground data-[disabled]:pointer-events-none data-[disabled]:opacity-50 data-[disabled]:text-quaternary";
    public const string CheckboxItem = "relative flex cursor-default select-none items-center gap-2 rounded-sm py-1.5 pl-8 pr-2 text-sm outline-none [&_svg]:size-3.5 [&_svg]:shrink-0 transition-colors focus:bg-accent focus:text-accent-foreground data-[disabled]:pointer-events-none data-[disabled]:opacity-50 data-[disabled]:text-quaternary";
    public const string RadioItem = "relative flex cursor-default select-none items-center gap-2 rounded-sm py-1.5 pl-8 pr-2 text-sm outline-none [&_svg]:size-3.5 [&_svg]:shrink-0 transition-colors focus:bg-accent focus:text-accent-foreground data-[disabled]:pointer-events-none data-[disabled]:opacity-50 data-[disabled]:text-quaternary";
    public const string Shortcut = "ml-auto text-xs tracking-widest text-quaternary";
    public const string SubTrigger = "flex cursor-default select-none items-center gap-2 rounded-sm px-2 py-1.5 text-sm outline-none [&_svg]:size-3.5 [&_svg]:shrink-0 focus:bg-accent focus:text-accent-foreground data-[state=open]:bg-accent data-[state=open]:text-accent-foreground";
    public const string SubContent = $"{ZIndex.Popover} min-w-[8rem] overflow-hidden rounded-md border border-secondary bg-popover text-popover-foreground shadow-md";
}

public static class Tabs
{
    public const string List = "inline-flex min-h-10 items-center justify-center rounded-md bg-secondary p-1 gap-1 text-tertiary";
    public const string ListVertical = "flex flex-col h-auto bg-secondary rounded-md p-1";
    public const string Trigger = $"inline-flex items-center justify-center whitespace-nowrap rounded-sm px-3 py-1.5 text-sm font-medium text-muted-foreground ring-offset-primary transition-all cursor-pointer {State.Focusable} disabled:pointer-events-none disabled:opacity-50 data-[state=active]:bg-brand-button data-[state=active]:text-brand-button data-[state=active]:shadow-sm";
    public const string TriggerDisabled = $"{Trigger} opacity-50 cursor-not-allowed";
    public const string Content = $"mt-2 ring-offset-primary {State.Focusable}";
}

public static class Alert
{
    public const string Base = "relative w-full rounded-lg border border-secondary p-4";
    public const string Title = "block mb-1 font-medium leading-none tracking-tight";
    public const string Description = "block text-sm text-quaternary";

    public static class Variant
    {
        public const string Default = "bg-background text-secondary";
        public const string Error = "border-error/50 bg-error-primary text-error-primary";
        public const string Success = "border-success/50 bg-success-primary text-success-primary";
        public const string Warning = "border-warning/50 bg-warning-primary text-warning-primary";
        public const string Info = "border-info/50 bg-info-solid/10 text-info-primary";
    }

    public const string Default = $"{Base} {Variant.Default}";
    public const string Error = $"{Base} {Variant.Error}";
    public const string Success = $"{Base} {Variant.Success}";
    public const string Warning = $"{Base} {Variant.Warning}";
    public const string Info = $"{Base} {Variant.Info}";
}

public static class Toggle
{
    public const string Base = $"inline-flex items-center justify-center rounded-md text-sm font-medium text-secondary transition-colors cursor-pointer select-none {State.Focusable} disabled:pointer-events-none disabled:opacity-50 data-[state=on]:bg-brand-secondary data-[state=on]:text-brand-primary data-[state=on]:border-brand data-[state=on]:hover:bg-brand-hover";

    public static class Size
    {
        public const string Sm = "h-9 px-2.5";
        public const string Md = "h-10 px-3";
        public const string Lg = "h-11 px-5";

        public static class Icon
        {
            public const string Sm = "h-8 w-8";
            public const string Md = "h-9 w-9";
            public const string Lg = "h-10 w-10";
        }
    }

    public static class Variant
    {
        public const string Default = "border border-secondary bg-transparent hover:bg-transparent-hover";
    }

    public const string DefaultSm = $"{Base} {Size.Sm} {Variant.Default}";
    public const string DefaultMd = $"{Base} {Size.Md} {Variant.Default}";
    public const string DefaultLg = $"{Base} {Size.Lg} {Variant.Default}";
    public const string Default = DefaultMd;

    public const string IconDefaultSm = $"{Base} {Size.Icon.Sm} {Variant.Default}";
    public const string IconDefaultMd = $"{Base} {Size.Icon.Md} {Variant.Default}";
    public const string IconDefaultLg = $"{Base} {Size.Icon.Lg} {Variant.Default}";
    public const string IconDefault = IconDefaultMd;
}

public static class Select
{
    public const string TriggerBase = $"flex w-full items-center justify-between rounded-md border border-input bg-background text-secondary placeholder:text-quaternary cursor-pointer [&_svg]:size-3 [&_svg]:shrink-0 [&_svg]:text-quaternary {State.Focusable} {State.Disabled}";

    public static class Size
    {
        public const string Sm = "h-8 px-2 text-xs";
        public const string Md = "h-10 px-3 text-sm";
        public const string Lg = "h-12 px-4 text-base";
    }

    public static class Group
    {
        public const string Root = "py-1";
        public const string Label = "px-2 py-1.5 text-xs font-semibold text-quaternary";
    }

    public const string Trigger = $"{TriggerBase} {Size.Md}";
    public const string Content = $"{ZIndex.Popover} max-h-96 min-w-[8rem] overflow-hidden rounded-md border border-secondary bg-popover text-popover-foreground shadow-lg font-body p-1";
    public const string Item = "relative flex w-full cursor-default select-none items-center rounded-sm py-1.5 pl-8 pr-2 text-sm outline-none focus:bg-accent focus:text-accent-foreground data-[disabled]:pointer-events-none data-[disabled]:opacity-50 data-[disabled]:text-quaternary";
    public const string ItemIndicator = "absolute left-2 inset-y-0 flex items-center [&_svg]:size-3";
    public const string Label = "py-1.5 pl-8 pr-2 text-sm font-semibold";
    public const string Separator = "h-px bg-quaternary";
    public const string ScrollButton = "flex items-center justify-center py-1 cursor-default text-muted-foreground";
    public const string Default = Trigger;
}

public static class Slider
{
    public const string Root = "relative flex w-full touch-none select-none items-center";
    public const string RootVertical = "relative flex flex-col touch-none select-none items-center";
    public const string Track = "relative h-2 w-full grow overflow-hidden rounded-full bg-quaternary";
    public const string TrackVertical = "relative w-2 h-full grow overflow-hidden rounded-full bg-quaternary";
    public const string Range = "absolute h-full bg-brand-solid";
    public const string Thumb = $"block h-5 w-5 rounded-full border-2 border-brand-solid bg-background shadow-lg transition-colors cursor-grab active:cursor-grabbing {State.Focusable} {State.Disabled}";
    public const string Default = Root;
}

public static class Checkbox
{
    public const string Root = $"peer h-4 w-4 p-0 shrink-0 rounded-sm border border-input bg-background flex items-center justify-center cursor-pointer {State.Focusable} {State.Disabled} data-[state=checked]:border-brand-solid data-[state=checked]:bg-brand-solid data-[state=checked]:text-primary-on-brand data-[state=indeterminate]:border-brand-solid data-[state=indeterminate]:bg-brand-solid data-[state=indeterminate]:text-primary-on-brand";
    public const string Indicator = "flex items-center justify-center text-current h-full w-full [&>*]:size-full";
    public const string Default = Root;
}

public static class Switch
{
    public const string Root = $"peer inline-flex h-5 w-9 shrink-0 cursor-pointer items-center rounded-full border p-0.5 transition-colors {State.Focusable} {State.Disabled} data-[state=checked]:bg-brand-solid data-[state=checked]:border-brand-solid data-[state=unchecked]:bg-quaternary data-[state=unchecked]:border-input";
    public const string Thumb = "pointer-events-none block size-4 rounded-full bg-background shadow-lg transition-transform data-[state=checked]:translate-x-3 data-[state=unchecked]:translate-x-0";
    public const string Default = Root;
}

public static class RadioGroup
{
    public const string Root = "grid gap-2";
    public const string RootHorizontal = "flex flex-row gap-4";
    public const string Item = $"aspect-square h-4 w-4 p-0 rounded-full border border-input bg-background cursor-pointer data-[state=checked]:border-brand-solid data-[state=checked]:bg-brand-solid {State.Focusable} {State.Disabled}";
    public const string Indicator = "hidden";
    public const string Default = Root;
}

public static class Popover
{
    public const string Content = $"{ZIndex.Popover} w-72 rounded-lg border border-secondary bg-popover p-4 text-popover-foreground shadow-xl font-body";
    public const string Default = Content;
}

public static class Tooltip
{
    public const string Content = $"{ZIndex.Tooltip} rounded-lg border border-secondary bg-popover px-3 py-1.5 text-sm text-popover-foreground shadow-xl font-body";
    public const string Default = Content;
}

public static class HoverCard
{
    public const string Content = $"{ZIndex.Popover} w-64 rounded-lg border border-secondary bg-popover p-4 text-popover-foreground shadow-xl font-body";
    public const string Default = Content;
}

public static class Toast
{
    public const string Viewport = "fixed top-0 left-0 right-0 z-[100] flex max-h-screen flex-col-reverse p-4 sm:left-auto sm:bottom-0 sm:top-auto sm:flex-col sm:max-w-[420px]";
    public const string ViewportBottomCenter = "fixed bottom-4 left-1/2 -translate-x-1/2 z-[100] flex flex-col gap-2 w-full max-w-[420px] p-4";
    public const string Base = "group pointer-events-auto relative flex flex-col gap-1 w-full overflow-hidden rounded-lg border border-secondary bg-background text-secondary p-6 pr-8 shadow-lg";
    public const string Title = "text-sm font-semibold";
    public const string Description = "text-sm text-quaternary";
    public const string Action = $"{Button.OutlineMd} h-8 px-3";
    public const string Close = "absolute right-2 top-2 rounded-md p-1 text-quaternary hover:text-secondary";
    public const string Default = Base;
}

public static class AlertDialog
{
    public const string Overlay = Dialog.Overlay;
    public const string Content = Dialog.Content;
    public const string Header = Dialog.Header;
    public const string Footer = "mt-6 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end";
    public const string Title = Dialog.Title;
    public const string Description = Dialog.Description;
    public const string Cancel = Button.NeutralMd;
    public const string Action = Button.Default;
    public const string Default = Content;
}

public static class Accordion
{
    public const string Root = "w-full border-0";
    public const string Item = "border-0 border-b border-secondary";
    public const string Header = "flex m-0 p-0";
    public const string Trigger = $"flex flex-1 w-full items-center justify-between py-4 text-sm font-medium text-secondary transition-all cursor-pointer hover:underline {State.Focusable} [&[data-state=open]>svg]:rotate-180";
    public const string Content = "overflow-hidden text-sm";
    public const string ContentInner = "pb-4 pt-0";
    public const string ChevronIcon = "ml-auto w-4 h-4 shrink-0 transition-transform duration-200 [&[data-state=open]]:rotate-180";
    public const string Default = Root;
}

public static class Collapsible
{
    public const string Root = "w-full";
    public const string Trigger = "flex items-center justify-between w-full cursor-pointer";
    public const string Content = "overflow-hidden";
    public const string TriggerIcon = "w-4 h-4 shrink-0 transition-transform duration-200 group-data-[state=open]:rotate-90";
    public const string Default = Root;
}

public static class NavigationMenu
{
    public const string Root = "relative z-10 flex max-w-max flex-1 items-center justify-center";
    public const string List = "group flex flex-1 list-none items-center justify-center gap-1";
    public const string ListVertical = "flex flex-col list-none gap-1";
    public const string Trigger = $"group inline-flex h-9 w-max items-center justify-center rounded-md bg-muted text-secondary pl-4 pr-2 py-2 text-sm font-medium transition-colors cursor-pointer hover:bg-accent hover:text-accent-foreground {State.Focusable} {State.Disabled} data-[state=open]:bg-accent data-[state=open]:text-accent-foreground";
    public const string TriggerVertical = $"group flex w-full items-center justify-between rounded-md bg-muted text-secondary px-3 py-2 text-sm font-medium transition-colors cursor-pointer hover:bg-accent data-[state=open]:bg-accent {State.Focusable} {State.Disabled}";
    public const string TriggerDisabled = "inline-flex h-9 w-max items-center justify-center rounded-md bg-muted text-secondary pl-4 pr-2 py-2 text-sm font-medium opacity-50 cursor-not-allowed";
    public const string TriggerIcon = "w-4 h-4 shrink-0 transition-transform";
    public const string TriggerIconRotate180 = $"{TriggerIcon} group-data-[state=open]:rotate-180";
    public const string TriggerIconRotate90 = $"{TriggerIcon} group-data-[state=open]:rotate-90";
    public const string Content = "left-0 top-0 w-full text-popover-foreground md:absolute md:w-auto";
    public const string ContentWide = $"{Content} w-[500px]";
    public const string ContentNarrow = $"{Content} w-[400px]";
    public const string ContentPopover = "absolute top-full left-0 p-2 bg-popover border border-secondary rounded-lg shadow-lg";
    public const string ContentPopoverSide = $"absolute left-full top-0 {ZIndex.Popover} ml-2 p-1 bg-popover border border-secondary rounded-lg shadow-lg";
    public const string Viewport = "absolute top-full left-0 mt-2 origin-top bg-popover border border-secondary rounded-lg shadow-lg overflow-hidden transition-all data-[state=open]:animate-in data-[state=closed]:animate-out";
    public const string Link = "block select-none space-y-1 rounded-sm p-3 leading-none no-underline outline-none transition-colors text-secondary hover:bg-accent hover:text-accent-foreground focus:bg-accent focus:text-accent-foreground";
    public const string LinkCompact = "block p-2 rounded-sm text-secondary hover:bg-accent transition-colors";
    public const string Indicator = "top-full z-[1] flex h-1.5 items-end justify-center overflow-hidden";
    public const string Default = Root;
}

public static class Menubar
{
    public const string Root = "flex h-10 items-center space-x-1 rounded-lg border border-secondary bg-background p-1";
    public const string Trigger = "flex cursor-default select-none items-center rounded-sm px-3 py-1.5 text-sm font-medium text-secondary outline-none focus:bg-accent data-[state=open]:bg-accent";
    public const string Content = DropdownMenu.Content;
    public const string Item = DropdownMenu.Item;
    public const string Separator = DropdownMenu.Separator;
    public const string Default = Root;
}

public static class Toolbar
{
    public const string Root = "flex w-full min-w-max rounded-lg border border-secondary bg-background p-1";
    public const string IconStyle = "[&_svg]:size-3.5 [&_svg]:shrink-0";
    public const string Button = $"inline-flex items-center justify-center flex-shrink-0 flex-grow-0 basis-auto rounded px-2.5 py-1.5 text-sm text-secondary outline-none hover:bg-accent focus:relative focus:shadow-[0_0_0_2px] focus:shadow-ring {IconStyle}";
    public const string ToggleGroup = "flex items-center gap-1";
    public const string ToggleItem = $"{Toggle.Default} {IconStyle}";
    public const string Separator = "mx-2.5 w-px bg-quaternary";
    public const string Default = Root;
}

public static class Progress
{
    public const string Base = "relative w-full overflow-hidden rounded-full bg-quaternary";

    public static class Size
    {
        public const string Xs = "h-1";
        public const string Sm = "h-2";
        public const string Md = "h-4";
        public const string Lg = "h-6";
    }

    public static class Variant
    {
        public const string Default = "bg-brand-solid";
        public const string Success = "bg-success-solid";
        public const string Warning = "bg-warning-solid";
        public const string Error = "bg-error-solid";
    }

    public const string Indeterminate = "!w-full relative overflow-hidden before:content-[''] before:absolute before:inset-0 before:bg-[linear-gradient(90deg,transparent,rgba(255,255,255,0.5)_25%,transparent_50%,rgba(255,255,255,0.5)_75%,transparent)] dark:before:bg-[linear-gradient(90deg,transparent,rgba(0,0,0,0.3)_25%,transparent_50%,rgba(0,0,0,0.3)_75%,transparent)] before:w-[200%] before:shimmer:motion-[0:translate-x-[-50%],100:translate-x-[0%]] before:shimmer:motion-duration-1000ms before:shimmer:motion-ease-linear before:shimmer:motion-loop";
    public const string Root = $"{Base} {Size.Md}";
    public const string IndicatorBase = "h-full w-full flex-1 rounded-full transition-transform";
    public const string Indicator = $"{IndicatorBase} {Variant.Default}";
    public const string Default = Root;

    public const string Label = "font-body text-sm font-medium text-primary leading-none";
    public const string Value = "font-body text-sm font-medium text-secondary tabular-nums leading-none";

    public static string IndicatorTransform(double value)
        => $"[transform:translateX(-{100 - System.Math.Clamp(value, 0, 100)}%)]";

    public static string ComposeIndicator(string? variant = null, bool indeterminate = false, params string?[] overrides)
        => Helper.Join("h-full w-full flex-1 transition-transform", variant ?? Variant.Default, indeterminate ? Indeterminate : null, Helper.Join(overrides));
}

public static class Avatar
{
    public const string Base = "relative flex shrink-0 overflow-hidden";

    public static class Size
    {
        public const string Xs = "h-6 w-6";
        public const string Sm = "h-8 w-8";
        public const string Md = "h-10 w-10";
        public const string Lg = "h-12 w-12";
        public const string Xl = "h-16 w-16";
        public const string Xl2 = "h-20 w-20";
    }

    public static class Shape
    {
        public const string Circle = "rounded-full";
        public const string Square = "rounded-md";
    }

    public const string Root = $"{Base} {Size.Md} {Shape.Circle}";
    public const string Image = "aspect-square h-full w-full";
    public const string Fallback = "flex h-full w-full items-center justify-center rounded-[inherit] bg-quaternary text-secondary";
    public const string Default = Root;
}

public static class ScrollArea
{
    public const string Root = "relative overflow-hidden min-h-0 min-w-0";
    public const string Bordered = "relative overflow-hidden rounded-md border border-secondary min-h-0 min-w-0";
    public const string Viewport = "h-full w-full rounded-[inherit]";
    public const string Scrollbar = "flex touch-none select-none transition-colors data-[orientation=vertical]:h-full data-[orientation=vertical]:w-2.5 data-[orientation=horizontal]:h-2.5 data-[orientation=horizontal]:flex-col";
    public const string Thumb = "relative flex-1 rounded-full bg-quaternary";
    public const string Default = Root;
}

public static class OtpField
{
    public const string Root = "flex gap-2";
    public const string Input = $"flex h-10 w-10 items-center justify-center rounded-md border border-input bg-background text-secondary text-center text-sm font-medium {State.Focusable} {State.Disabled}";
    public const string Default = Root;
}

public static class Skeleton
{
    public const string Base = "animate-pulse bg-quaternary";

    public static class Shape
    {
        public const string Rectangle = "rounded-md";
        public const string Circle = "rounded-full";
        public const string Square = "rounded-md aspect-square";
    }

    public static class Size
    {
        public const string Xs = "h-2";
        public const string Sm = "h-3";
        public const string Md = "h-4";
        public const string Lg = "h-6";
        public const string Xl = "h-8";
    }

    public const string Default = $"{Base} {Shape.Rectangle}";
    public const string Text = $"{Default} h-4 w-3/4";
    public const string TextSm = $"{Default} h-3 w-1/2";
    public const string TextLg = $"{Default} h-6 w-2/3";
    public const string Avatar = $"{Base} {Shape.Circle} h-12 w-12";
    public const string AvatarSm = $"{Base} {Shape.Circle} h-8 w-8";
    public const string AvatarLg = $"{Base} {Shape.Circle} h-16 w-16";
    public const string Card = $"{Default} h-[200px] w-full rounded-lg";
    public const string Button = $"{Default} h-10 w-24";
    public const string Input = $"{Default} h-10 w-full";
}

public static class Accessibility
{
    public const string ScreenReaderOnly = "sr-only";
    public const string NotScreenReaderOnly = "not-sr-only";
    public const string SkipLink = "absolute left-0 top-0 z-[9999] px-4 py-2 bg-brand-solid text-primary-on-brand -translate-y-full focus:translate-y-0 transition-transform";

    public static class Motion
    {
        public const string Safe = "motion-safe:transition-all motion-safe:duration-200";
        public const string Reduce = "motion-reduce:transition-none motion-reduce:animate-none";
        public const string Respectful = $"{Safe} {Reduce}";
        public const string ReduceFade = "motion-reduce:opacity-100 motion-reduce:transform-none";
    }

    public static class Aria
    {
        public const string Expanded = "aria-expanded:rotate-180 transition-transform";
        public const string Selected = "aria-selected:bg-accent aria-selected:text-accent-foreground";
        public const string Checked = "aria-checked:bg-brand-solid aria-checked:text-primary-on-brand";
        public const string Disabled = "aria-disabled:opacity-50 aria-disabled:cursor-not-allowed aria-disabled:pointer-events-none";
        public const string Invalid = "aria-[invalid=true]:border-error aria-[invalid=true]:focus-visible:ring-error/30";
        public const string Required = "aria-required:after:content-['*'] aria-required:after:ml-0.5 aria-required:after:text-error-primary";
        public const string Busy = "aria-busy:opacity-70 aria-busy:cursor-wait";
        public const string CurrentPage = "aria-[current=page]:bg-accent aria-[current=page]:text-accent-foreground aria-[current=page]:font-medium";
        public const string CurrentStep = "aria-[current=step]:bg-brand-solid aria-[current=step]:text-primary-on-brand";
    }

    public static class Focus
    {
        public const string HighContrast = "focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-primary";
        public const string Within = "focus-within:ring-2 focus-within:ring-ring focus-within:ring-offset-2";
        public const string None = "focus:outline-none focus-visible:ring-0";
        public const string Sentinel = "absolute h-px w-px p-0 -m-px overflow-hidden whitespace-nowrap border-0 focus:outline-none";
    }

    public static string RequiredLabel(string baseLabel)
        => $"{baseLabel} after:content-['*'] after:ml-0.5 after:text-error-primary";
}

public static class Container
{
    public const string Xs = "mx-auto max-w-xs";
    public const string Sm = "mx-auto max-w-sm";
    public const string Md = "mx-auto max-w-md";
    public const string Lg = "mx-auto max-w-lg";
    public const string Xl = "mx-auto max-w-xl";
    public const string Xl2 = "mx-auto max-w-2xl";
    public const string Xl3 = "mx-auto max-w-3xl";
    public const string Xl4 = "mx-auto max-w-4xl";
    public const string Xl5 = "mx-auto max-w-5xl";
    public const string Xl6 = "mx-auto max-w-6xl";
    public const string Xl7 = "mx-auto max-w-7xl";
    public const string Full = "mx-auto max-w-full";
    public const string Prose = "mx-auto max-w-prose";
    public const string Screen = "mx-auto max-w-screen-xl";
}

public static class Panel
{
    public const string Sidebar = "w-1/4 min-w-48 flex-shrink-0";
    public const string SidebarNarrow = "w-1/5 min-w-40 flex-shrink-0";
    public const string Side = "w-1/3 min-w-48 flex-shrink-0";
    public const string Wide = "w-2/5 min-w-64 flex-shrink-0";
    public const string Fill = "flex-1 min-w-0";
}

public static class Breadcrumb
{
    public const string Root = "flex items-center gap-2 text-sm";
    public const string List = "flex items-center gap-2";
    public const string Item = "text-quaternary";
    public const string Link = $"text-secondary hover:text-primary transition-colors cursor-pointer {State.Focusable}";
    public const string Separator = "text-quaternary";
    public const string Page = "font-medium text-secondary";
    public const string Ellipsis = "text-quaternary";
}

public static class FormField
{
    public const string Root = "flex flex-col gap-1.5";
    public const string Label = "text-sm font-medium leading-none";
    public const string LabelRequired = $"{Label} after:content-['*'] after:ml-1 after:text-error-primary";
    public const string HelpText = "text-xs text-quaternary";
    public const string ErrorText = "block text-xs text-error-primary";
    public const string SuccessText = "block text-xs text-success-primary";
    public const string WarningText = "block text-xs text-warning-primary";
    public const string ParamRow = "flex items-center gap-2 mb-1";
}

public static class Transition
{
    public const string None = "transition-none";
    public const string Fast = "transition-all duration-150 ease-in-out";
    public const string Normal = "transition-all duration-200 ease-in-out";
    public const string Slow = "transition-all duration-300 ease-in-out";
    public const string Slower = "transition-all duration-500 ease-in-out";

    public static class Property
    {
        public const string All = "transition-all duration-200";
        public const string Colors = "transition-colors duration-200";
        public const string Transform = "transition-transform duration-200";
        public const string Opacity = "transition-opacity duration-200";
        public const string Shadow = "transition-shadow duration-200";
    }

    public static class Ease
    {
        public const string Linear = "ease-linear";
        public const string In = "ease-in";
        public const string Out = "ease-out";
        public const string InOut = "ease-in-out";
    }
}

public static class Responsive
{
    public const string HiddenMobile = "hidden sm:block";
    public const string HiddenTablet = "hidden md:block";
    public const string HiddenDesktop = "lg:hidden";
    public const string VisibleMobile = "sm:hidden";
    public const string VisibleTablet = "md:hidden lg:block";
    public const string ColToRow = "flex flex-col sm:flex-row";
    public const string RowToCol = "flex flex-row sm:flex-col";
    public const string ColToRowMd = "flex flex-col md:flex-row";
    public const string CenterToLeft = "text-center sm:text-left";
    public const string LeftToCenter = "text-left sm:text-center";
    public const string CenterToEnd = "justify-center sm:justify-end";
    public const string CenterToStart = "justify-center sm:justify-start";
    public const string CenterToSpaceBetween = "justify-center sm:justify-between";
}

public static class Pagination
{
    public const string Root = "flex items-center justify-center gap-1";
    public const string List = "flex items-center gap-1";
    public const string Item = $"inline-flex items-center justify-center w-10 h-10 rounded-md border border-input text-secondary text-sm font-medium cursor-pointer hover:bg-accent hover:text-accent-foreground {Transition.Property.Colors} {State.Focusable}";
    public const string Active = "inline-flex items-center justify-center w-10 h-10 rounded-md bg-brand-solid text-primary-on-brand text-sm font-medium";
    public const string Disabled = "pointer-events-none opacity-50 cursor-not-allowed";
    public const string Ellipsis = "px-2 text-quaternary";
    public const string Previous = $"{Item} [&_svg]:size-4 [&_svg]:shrink-0";
    public const string Next = $"{Item} [&_svg]:size-4 [&_svg]:shrink-0";
}

public static class Sheet
{
    public const string Overlay = "fixed inset-0 bg-black/70 backdrop-blur-sm";
    public const string Base = $"fixed {ZIndex.Modal} bg-background text-secondary p-6 shadow-lg transition ease-in-out data-[state=open]:animate-in data-[state=closed]:animate-out data-[state=closed]:duration-300 data-[state=open]:duration-500";

    public static class Side
    {
        public const string Top = "inset-x-0 top-0 border-b data-[state=closed]:slide-out-to-top data-[state=open]:slide-in-from-top";
        public const string Bottom = "inset-x-0 bottom-0 border-t data-[state=closed]:slide-out-to-bottom data-[state=open]:slide-in-from-bottom";
        public const string Left = "inset-y-0 left-0 h-full w-3/4 border-r sm:max-w-sm data-[state=closed]:slide-out-to-left data-[state=open]:slide-in-from-left";
        public const string Right = "inset-y-0 right-0 h-full w-3/4 border-l sm:max-w-sm data-[state=closed]:slide-out-to-right data-[state=open]:slide-in-from-right";
    }

    public const string Header = "flex flex-col gap-2 text-center sm:text-left";
    public const string Footer = "flex flex-col-reverse sm:flex-row sm:justify-end sm:gap-2";
    public const string Title = "text-lg font-semibold text-secondary";
    public const string Description = "text-sm text-quaternary";
    public const string CloseButton = $"absolute right-4 top-4 rounded-sm opacity-70 ring-offset-background transition-opacity hover:opacity-100 {State.Focusable}";
    public const string Default = $"{Base} {Side.Right}";
}

public static class Drawer
{
    public const string Overlay = $"fixed inset-0 {ZIndex.Modal} bg-black/80";
    public const string Content = $"fixed inset-x-0 bottom-0 {ZIndex.Modal} mt-24 flex h-auto flex-col rounded-t-[10px] border border-secondary bg-background text-secondary";
    public const string Handle = "mx-auto mt-4 h-2 w-[100px] rounded-full bg-quaternary";
    public const string Header = "grid gap-1.5 p-4 text-center sm:text-left";
    public const string Footer = "mt-auto flex flex-col gap-2 p-4";
    public const string Title = "text-lg font-semibold leading-none tracking-tight";
    public const string Description = "text-sm text-quaternary";

    public static class Snap
    {
        public const string Quarter = "max-h-[25vh]";
        public const string Half = "max-h-[50vh]";
        public const string ThreeQuarter = "max-h-[75vh]";
        public const string Full = "max-h-[calc(100vh-2rem)]";
    }

    public const string Default = Content;
}

public static class Command
{
    public const string Root = "flex h-full w-full flex-col overflow-hidden rounded-md bg-popover text-popover-foreground border border-secondary";
    public const string Dialog = "overflow-hidden p-0 shadow-lg [&_[cmdk-group-heading]]:px-2 [&_[cmdk-group-heading]]:font-medium [&_[cmdk-group-heading]]:text-quaternary [&_[cmdk-group]:not([hidden])_~[cmdk-group]]:pt-0 [&_[cmdk-group]]:px-2 [&_[cmdk-input-wrapper]_svg]:h-5 [&_[cmdk-input-wrapper]_svg]:w-5 [&_[cmdk-input]]:h-12 [&_[cmdk-item]]:px-2 [&_[cmdk-item]]:py-3 [&_[cmdk-item]_svg]:h-5 [&_[cmdk-item]_svg]:w-5";
    public const string InputWrapper = "flex items-center border-b border-secondary px-3";
    public const string Input = "flex h-11 w-full rounded-md bg-transparent py-3 text-sm outline-none placeholder:text-quaternary disabled:cursor-not-allowed disabled:opacity-50";
    public const string List = "max-h-[300px] overflow-y-auto overflow-x-hidden";
    public const string Empty = "py-6 text-center text-sm text-quaternary";
    public const string Group = "overflow-hidden p-1 text-secondary";
    public const string GroupHeading = "px-2 py-1.5 text-xs font-medium text-quaternary";
    public const string Item = "relative flex cursor-default select-none items-center gap-2 rounded-sm px-2 py-1.5 text-sm outline-none [&_svg]:size-3.5 [&_svg]:shrink-0 aria-selected:bg-accent aria-selected:text-accent-foreground data-[disabled]:pointer-events-none data-[disabled]:opacity-50 data-[disabled]:text-quaternary";
    public const string Shortcut = "ml-auto text-xs tracking-widest text-quaternary";
    public const string Separator = "h-px bg-quaternary";
    public const string Default = Root;
}

public static class AspectRatio
{
    public const string Base = "relative w-full overflow-hidden";

    public static class Ratio
    {
        public const string Square = "aspect-square";
        public const string Video = "aspect-video";
        public const string Portrait = "aspect-[3/4]";
        public const string Wide = "aspect-[2/1]";
        public const string Photo = "aspect-[4/3]";
    }

    public const string PlaceholderContent = "bg-quaternary rounded-md w-full h-full flex items-center justify-center";
    public const string Default = $"{Base} {Ratio.Video}";
}

public static class Label
{
    public const string Base = "text-sm font-medium leading-none peer-disabled:cursor-not-allowed peer-disabled:opacity-70";
    public const string Required = $"{Base} after:content-['*'] after:ml-0.5 after:text-error-primary";
    public const string Optional = $"{Base} after:content-['(optional)'] after:ml-1 after:text-quaternary after:text-xs after:font-normal";
    public const string Error = $"{Base} text-error-primary";
    public const string Default = Base;
}

public static class DragDrop
{
    public static class Item
    {
        public const string Base = "p-3 border border-secondary rounded-md bg-secondary text-secondary cursor-grab active:cursor-grabbing hover:bg-secondary-hover transition-colors";
        public const string Dashed = "p-4 border-2 border-dashed border-brand-solid rounded-md bg-secondary text-secondary cursor-grab active:cursor-grabbing hover:bg-tertiary transition-colors";
        public const string Dragging = $"opacity-50 cursor-grabbing {Tokens.Shadow.Lg}";
        public const string Disabled = "opacity-50 cursor-not-allowed";
        public const string Default = Base;
    }

    public static class Draggable
    {
        public const string Base = "p-4 border border-secondary rounded-md bg-secondary text-secondary cursor-grab active:cursor-grabbing hover:bg-secondary-hover transition-colors";
        public const string Dashed = "p-4 border-2 border-dashed border-brand-solid rounded-md bg-secondary text-secondary cursor-grab active:cursor-grabbing hover:bg-tertiary transition-colors";
        public const string Dragging = $"opacity-50 cursor-grabbing {Tokens.Shadow.Lg}";
        public const string Disabled = "p-4 border-2 border-dashed border-input rounded-md bg-muted text-muted-foreground opacity-50 cursor-not-allowed";
        public const string Default = Base;
    }

    public static class Droppable
    {
        public const string Base = "p-8 border-2 border-dashed rounded-md min-h-[100px] flex items-center justify-center transition-colors";
        public const string Default = $"{Base} border-secondary bg-muted text-secondary";
        public const string Success = $"{Base} border-success bg-success-primary text-success-primary";
        public const string Info = $"{Base} border-info bg-info-solid/10 text-info-primary";
        public const string Disabled = $"{Base} border-input bg-muted text-muted-foreground opacity-50";
    }

    public const string Container = "flex flex-col gap-2";
    public const string ContainerHorizontal = "flex flex-row gap-2 flex-wrap";
    public const string Overlay = "bg-popover text-popover-foreground border border-secondary rounded-md shadow-xl p-3 cursor-grabbing";
    public const string OverlayContent = "p-4 border-2 border-brand-solid rounded-md bg-brand-solid/20 text-secondary shadow-lg";
    public const string DropZone = "border-2 border-dashed border-secondary bg-muted text-secondary rounded-lg p-4 transition-colors";
    public const string DropZoneActive = "border-brand-solid bg-brand-solid/10";
}

public static class FileUpload
{
    public static class Zone
    {
        public const string Base = "border-2 border-dashed border-secondary bg-muted text-secondary rounded-lg p-8 text-center cursor-pointer hover:border-tertiary transition-colors";
        public const string Compact = "border-2 border-dashed border-secondary bg-muted text-secondary rounded-lg p-4 text-center cursor-pointer hover:border-tertiary transition-colors";
        public const string Active = "border-brand-solid bg-brand-solid/10";
        public const string ActiveRing = "ring-2 ring-brand-solid ring-offset-2 ring-offset-background";
        public const string Disabled = "opacity-50 cursor-not-allowed hover:border-secondary";
        public const string Wrapper = "relative";
        public const string DragOverlay = "absolute inset-0 bg-brand-solid/10 border-2 border-dashed border-brand-solid rounded-md flex items-center justify-center pointer-events-none z-10";
        public const string Default = Base;

        public const string Images = "border-2 border-dashed border-success bg-success-primary text-success-primary rounded-lg p-4 text-center cursor-pointer hover:border-success-solid transition-colors";
        public const string Documents = "border-2 border-dashed border-error bg-error-primary text-error-primary rounded-lg p-4 text-center cursor-pointer hover:border-error-solid transition-colors";
        public const string Code = "border-2 border-dashed border-brand bg-brand-primary-alt text-brand-primary rounded-lg p-4 text-center cursor-pointer hover:border-brand-solid transition-colors";
    }

    public static class Icon
    {
        public const string Base = "w-8 h-8 mx-auto text-quaternary";
        public const string Success = "w-8 h-8 mx-auto text-success-primary";
        public const string Error = "w-8 h-8 mx-auto text-error-primary";
        public const string Brand = "w-8 h-8 mx-auto text-brand-primary";
        public const string Info = "w-8 h-8 mx-auto text-info-primary";
        public const string Disabled = "w-8 h-8 mx-auto text-muted-foreground";
    }

    public const string FileList = "flex flex-col gap-2 mt-4";
    public const string FileItem = "flex items-center gap-3 p-3 rounded-md border border-secondary bg-quaternary text-secondary";
    public const string FileName = "flex-1 text-sm truncate";
    public const string FileSize = "text-xs text-quaternary";
    public const string RemoveButton = "p-1 rounded hover:bg-tertiary text-quaternary hover:text-secondary transition-colors";
    public const string TypeIcon = "w-8 h-8 mx-auto";
}

public static class Media
{
    public const string VideoContainer = "w-full aspect-video rounded-lg overflow-hidden bg-black flex items-center justify-center";
    public const string EmptyState = "w-full aspect-video rounded-lg bg-quaternary text-secondary flex items-center justify-center";
    public const string ImageEmptyState = "w-full h-64 rounded-lg bg-quaternary text-secondary flex items-center justify-center";
    public const string PlaceholderIcon = "w-12 h-12 text-quaternary";
    public const string PlaceholderText = "text-quaternary";
    public const string PlaceholderHint = $"{Text.Caption} text-quaternary";
    public const string Fill = "w-full h-full object-contain";
    public const string CanvasFill = "block max-w-full max-h-full";
    public const string Mirror = "-scale-x-100";
    public const string Default = VideoContainer;
}

public static class ContentGrid
{
    public const string Default = "grid gap-px";
    public const string Bordered = "grid gap-px rounded-lg border border-secondary overflow-hidden bg-accent";
    public const string Header = "bg-accent text-muted-foreground text-xs font-medium uppercase tracking-wider px-4 py-2.5";
    public const string Cell = "bg-card px-4 py-2.5 text-sm";
    public const string CellMuted = "bg-card px-4 py-2.5 text-sm text-muted-foreground";
}

public static class DataTable
{
    public const string Default = "rounded-lg border border-secondary bg-card text-card-foreground shadow-sm overflow-hidden";
    public const string Header = "bg-accent text-muted-foreground text-xs font-medium uppercase tracking-wider";
    public const string Row = "border-b border-secondary/20 hover:bg-accent transition-colors";
    public const string RowClickable = "border-b border-secondary/20 hover:bg-accent transition-colors cursor-pointer";
    public const string Cell = "px-4 py-3 text-sm";
    public const string HeaderCell = "px-4 py-3 relative select-none overflow-visible";
    public const string DataCell = "overflow-hidden text-ellipsis whitespace-nowrap";
    public const string Pagination = "flex items-center justify-between px-4 py-3 border-t border-secondary/20 text-sm text-muted-foreground";
    public const string PaginationButton = "px-2 py-1 rounded text-sm bg-transparent border-0 cursor-pointer text-inherit disabled:opacity-50 disabled:cursor-default hover:bg-accent";
    public const string PageNumber = "px-2 py-1 rounded text-sm bg-transparent border-0 cursor-pointer text-inherit min-w-[2rem]";
    public const string PageNumberActive = "px-2 py-1 rounded text-sm border-0 cursor-pointer min-w-[2rem] bg-brand-solid text-primary-on-brand font-semibold";
    public const string EmptyState = "flex flex-col items-center justify-center py-12 text-muted-foreground";
    public const string ResizeHandle = "absolute w-[3px] rounded-full cursor-col-resize z-[1] bg-quaternary opacity-50 transition-all duration-150 top-[20%] bottom-[20%] hover:opacity-100 hover:top-0 hover:bottom-0";
}

public static class Chart
{
    public const string Container = "w-full h-full";
    public const string ContainerSm = "w-full h-48";
    public const string ContainerMd = "w-full h-64";
    public const string ContainerLg = "w-full h-80";
    public const string ContainerXl = "w-full h-96";
    public const string Default = Container;
}

public static class Calendar
{
    public const string Root = "p-3 rounded-lg border border-secondary bg-background text-secondary select-none";
    public const string Header = "flex items-center justify-between pb-2 mb-2";
    public const string HeaderTitle = "text-sm font-semibold text-primary";
    public const string NavButton = $"inline-flex items-center justify-center w-8 h-8 rounded-md text-secondary hover:bg-accent hover:text-accent-foreground cursor-pointer disabled:opacity-40 disabled:pointer-events-none {Transition.Property.Colors} {State.Focusable} [&_svg]:size-4";
    public const string Grid = "flex flex-col gap-1";
    public const string Row = "grid grid-cols-7 gap-1";
    public const string Weekday = "text-xs font-medium text-quaternary text-center h-8 inline-flex items-center justify-center";
    public const string Day = $"inline-flex items-center justify-center h-9 w-full rounded-md text-sm text-secondary cursor-pointer hover:bg-accent hover:text-accent-foreground {Transition.Property.Colors} {State.Focusable}";
    public const string DaySelected = "bg-brand-solid text-primary-on-brand hover:bg-brand-solid/90 hover:text-primary-on-brand";
    public const string DayToday = "ring-1 ring-inset ring-brand";
    public const string DayOutside = "text-quaternary/60";
    public const string DayDisabled = "pointer-events-none opacity-40";
    public const string Default = Root;
}

public static class DatePicker
{
    public const string Trigger = $"inline-flex items-center justify-between gap-2 h-10 px-3 rounded-md border border-secondary bg-background text-secondary text-sm cursor-pointer hover:bg-accent hover:text-accent-foreground {Transition.Property.Colors} {State.Focusable} data-[placeholder=true]:text-quaternary [&_svg]:size-4 [&_svg]:shrink-0 [&_svg]:text-quaternary min-w-[200px]";
    public const string TriggerSm = $"inline-flex items-center justify-between gap-2 h-8 px-2.5 rounded-md border border-secondary bg-background text-secondary text-xs cursor-pointer hover:bg-accent {Transition.Property.Colors} {State.Focusable} data-[placeholder=true]:text-quaternary [&_svg]:size-3.5 min-w-[180px]";
    public const string TriggerLg = $"inline-flex items-center justify-between gap-2 h-12 px-4 rounded-md border border-secondary bg-background text-secondary text-base cursor-pointer hover:bg-accent {Transition.Property.Colors} {State.Focusable} data-[placeholder=true]:text-quaternary [&_svg]:size-5 min-w-[240px]";
    public const string Content = $"{ZIndex.Overlay} rounded-lg border border-secondary bg-popover p-0 shadow-lg outline-none data-[state=open]:animate-in data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:fade-in-0 data-[state=closed]:zoom-out-95 data-[state=open]:zoom-in-95";
    public const string Default = Trigger;
}

public static class ColorPicker
{
    public const string Trigger = $"inline-flex items-center gap-2 h-10 px-3 rounded-md border border-secondary bg-background text-secondary text-sm cursor-pointer hover:bg-accent {Transition.Property.Colors} {State.Focusable}";
    public const string Swatch = "w-6 h-6 rounded-sm border border-secondary shrink-0";
    public const string SwatchSm = "w-5 h-5 rounded-sm border border-secondary shrink-0";
    public const string SwatchLg = "w-8 h-8 rounded-md border border-secondary shrink-0";
    public const string Content = $"{ZIndex.Overlay} w-64 rounded-lg border border-secondary bg-popover p-3 shadow-lg outline-none flex flex-col gap-3 data-[state=open]:animate-in data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:fade-in-0";
    public const string SaturationArea = "relative w-full h-40 rounded-md cursor-crosshair overflow-hidden";
    public const string HueTrack = "relative w-full h-3 rounded-full cursor-pointer";
    public const string AlphaTrack = "relative w-full h-3 rounded-full cursor-pointer bg-[linear-gradient(45deg,#ccc_25%,transparent_25%),linear-gradient(-45deg,#ccc_25%,transparent_25%),linear-gradient(45deg,transparent_75%,#ccc_75%),linear-gradient(-45deg,transparent_75%,#ccc_75%)] bg-[length:8px_8px] bg-[position:0_0,0_4px,4px_-4px,-4px_0]";
    public const string Thumb = "absolute w-4 h-4 -translate-x-1/2 -translate-y-1/2 rounded-full border-2 border-white shadow-md pointer-events-none";
    public const string HueThumb = "absolute top-1/2 w-3 h-3 -translate-x-1/2 -translate-y-1/2 rounded-full border-2 border-white shadow-md pointer-events-none";
    public const string HexInput = $"w-full h-8 px-2 rounded-md border border-secondary bg-background text-secondary text-xs font-mono outline-none {State.Focusable}";
    public const string PresetsGrid = "grid grid-cols-8 gap-1.5";
    public const string PresetSwatch = $"w-6 h-6 rounded-sm border border-secondary cursor-pointer hover:ring-2 hover:ring-brand {Transition.Property.Colors}";
    public const string Default = Trigger;
}

public static class TimePicker
{
    public const string Trigger = $"inline-flex items-center justify-between gap-2 h-10 px-3 rounded-md border border-secondary bg-background text-secondary text-sm font-mono cursor-pointer hover:bg-accent {Transition.Property.Colors} {State.Focusable} data-[placeholder=true]:text-quaternary [&_svg]:size-4 [&_svg]:shrink-0 [&_svg]:text-quaternary min-w-[140px]";
    public const string Content = $"{ZIndex.Overlay} rounded-lg border border-secondary bg-popover p-2 shadow-lg outline-none flex items-stretch gap-1 data-[state=open]:animate-in data-[state=closed]:animate-out";
    public const string Column = "flex flex-col h-56 overflow-y-auto snap-y snap-mandatory scroll-smooth w-14 scrollbar-thin";
    public const string ColumnSeparator = "self-center text-quaternary font-mono";
    public const string Item = $"snap-center shrink-0 h-10 flex items-center justify-center text-sm font-mono text-secondary rounded-md cursor-pointer hover:bg-accent hover:text-accent-foreground {Transition.Property.Colors}";
    public const string ItemSelected = "bg-brand-secondary text-brand-primary font-semibold";
    public const string Default = Trigger;
}

public static class RichTextEditor
{
    public const string Root = $"flex flex-col w-full rounded-md border border-secondary bg-background text-secondary overflow-hidden focus-within:ring-2 focus-within:ring-focus-ring/30 focus-within:ring-offset-2 focus-within:ring-offset-primary";
    public const string Toolbar = "flex flex-wrap items-center gap-0.5 p-1 border-b border-secondary bg-surface";
    public const string ToolbarButton = $"inline-flex items-center justify-center h-8 w-8 rounded-md text-secondary hover:bg-accent hover:text-accent-foreground data-[active=true]:bg-brand-secondary data-[active=true]:text-brand-primary disabled:pointer-events-none disabled:opacity-50 {Transition.Property.Colors} [&_svg]:size-4";
    public const string ToolbarSeparator = "w-px h-6 bg-secondary mx-1";
    public const string Content = "min-h-[120px] max-h-[400px] overflow-y-auto px-3 py-2 text-sm text-secondary outline-none prose prose-sm max-w-none [&_h1]:text-2xl [&_h1]:font-semibold [&_h2]:text-xl [&_h2]:font-semibold [&_h3]:text-lg [&_h3]:font-semibold [&_ul]:list-disc [&_ul]:pl-6 [&_ol]:list-decimal [&_ol]:pl-6 [&_blockquote]:border-l-4 [&_blockquote]:border-quaternary [&_blockquote]:pl-4 [&_blockquote]:italic [&_code]:font-mono [&_code]:text-xs [&_code]:bg-quaternary [&_code]:px-1 [&_code]:rounded [&_a]:text-brand-primary [&_a]:underline empty:before:content-[attr(data-placeholder)] empty:before:text-quaternary empty:before:pointer-events-none";
    public const string Default = Root;
}

public static class CodeEditor
{
    public const string Root = $"relative w-full rounded-md border border-secondary bg-surface overflow-hidden focus-within:ring-2 focus-within:ring-focus-ring/30 focus-within:ring-offset-2 focus-within:ring-offset-primary";
    public const string Header = "flex items-center justify-between px-3 py-1.5 border-b border-secondary bg-background";
    public const string LanguageBadge = "inline-flex items-center h-5 px-2 rounded-sm text-xs font-mono font-medium text-quaternary bg-quaternary/10";
    public const string Body = "relative flex overflow-auto font-mono text-sm leading-6";
    public const string Gutter = "select-none text-right text-quaternary/60 px-2 py-2 border-r border-secondary bg-background font-mono text-xs sticky left-0";
    public const string Content = "flex-1 py-2 pl-3 pr-2 outline-none whitespace-pre tab-size-2 text-secondary caret-brand bg-transparent min-h-[120px] resize-none";
    public const string Line = "min-h-[1.5em]";
    public const string Default = Root;
}

public static class Carousel
{
    public const string Root = "relative w-full overflow-hidden group/carousel";
    public const string Viewport = "relative overflow-hidden w-full h-full";
    public const string Track = "flex transition-transform duration-300 ease-out";
    public const string TrackVertical = "flex flex-col transition-transform duration-300 ease-out";
    public const string Slide = "relative shrink-0 grow-0 basis-full min-w-0";
    public const string NavButton = $"absolute top-1/2 -translate-y-1/2 inline-flex items-center justify-center w-10 h-10 rounded-full bg-background/80 border border-secondary backdrop-blur text-secondary shadow-sm hover:bg-background opacity-0 group-hover/carousel:opacity-100 disabled:pointer-events-none disabled:opacity-30 {Transition.Property.All} [&_svg]:size-4";
    public const string Previous = $"{NavButton} left-2";
    public const string Next = $"{NavButton} right-2";
    public const string Indicators = "absolute bottom-3 inset-x-0 z-[1] flex items-center justify-center gap-1.5 pointer-events-none";
    public const string Indicator = "w-2 h-2 rounded-full bg-white/50 pointer-events-auto cursor-pointer hover:bg-white transition-colors";
    public const string IndicatorActive = "w-6 bg-white";
    public const string Default = Root;
}

public static class FeedScroller
{
    public const string Root = "relative h-full w-full overflow-y-auto snap-y snap-mandatory scroll-smooth overscroll-contain [scrollbar-width:none] [&::-webkit-scrollbar]:hidden";
    public const string Slide = "relative h-full w-full snap-start snap-always flex items-stretch justify-center [content-visibility:auto]";
    public const string SlideMedia = "absolute inset-0 w-full h-full object-cover pointer-events-none";
    public const string SlideOverlay = "relative z-[1] w-full h-full flex flex-col justify-end p-4 bg-gradient-to-t from-black/60 via-transparent to-transparent text-white";
    public const string MuteToggle = "absolute top-3 right-3 z-[2] inline-flex items-center justify-center w-10 h-10 rounded-full bg-black/40 text-white backdrop-blur-sm hover:bg-black/60 transition-colors [&_svg]:size-5";
    public const string Default = Root;
}
