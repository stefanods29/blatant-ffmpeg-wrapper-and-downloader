using System.Windows;
using System.Windows.Controls;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

public partial class MainWindow
{
    private FormatCategory conversionCategory = FormatCategory.Video;
    private (Button Button, FormatCategory Category, string Title, string Description)[] conversionPages = [];
    private readonly Dictionary<FormatCategory, ConvertDraft> convertDrafts = [];

    private void InitializeConvertNavigation()
    {
        conversionPages =
        [
            (VideoConvertNav, FormatCategory.Video, T("Convert video"), T("Choose a video file and an output format.")),
            (AudioConvertNav, FormatCategory.Audio, T("Convert audio"), T("Choose an audio or video file and an audio output format.")),
            (ImageConvertNav, FormatCategory.Image, T("Convert images"), T("Choose an image or video file and an image output format.")),
            (SubtitleConvertNav, FormatCategory.Subtitles, T("Convert subtitles"), T("Choose a subtitle file or a video with a subtitle track.")),
            (OtherConvertNav, FormatCategory.Other, T("Convert data"), T("Choose a source file and a data output format.")),
        ];
        foreach (var (button, category, _, _) in conversionPages)
        {
            button.Click += (_, _) =>
            {
                ShowConvertCategory(category);
                ConvertInput.Focus();
            };
        }
        ConvertReferenceButton.Click += async (_, _) => await ShowFormatCatalogAsync();
    }

    private void ShowConvertCategory(FormatCategory category, MediaProfile? profile = null)
    {
        if (job is not null) return;
        if (category != conversionCategory)
        {
            convertDrafts[conversionCategory] = new ConvertDraft(ConvertInput.Text,
                ConvertOutput.Text == suggestedOutput ? "" : ConvertOutput.Text,
                ConvertPreset.SelectedItem as MediaProfile, ConvertStart.Text, ConvertDuration.Text,
                ConvertVideoFilter.Text, ConvertExtra.Text, ConvertOverwrite.IsChecked == true, ConvertMoreOptions.IsExpanded);

            conversionCategory = category;
            var draft = convertDrafts.GetValueOrDefault(category) ?? new ConvertDraft();
            ConvertInput.Clear();
            ConvertOutput.Clear();
            suggestedOutput = "";
            ConvertStart.Text = draft.Start;
            ConvertDuration.Text = draft.Duration;
            ConvertVideoFilter.Text = draft.Filter;
            ConvertExtra.Text = draft.Arguments;
            ConvertOverwrite.IsChecked = draft.Overwrite;
            ConvertMoreOptions.IsExpanded = draft.MoreOptions;
            SetConvertCategory(category, profile ?? draft.Profile);
            ConvertInput.Text = draft.Input;
            if (draft.Output.Length > 0 && (profile is null || profile.Name == draft.Profile?.Name))
            {
                ConvertOutput.Text = draft.Output;
                ConvertFormatChanged();
            }
            ConvertForm.ScrollToTop();
        }
        else if (profile is not null)
        {
            SetConvertCategory(category, profile);
        }

        SetBatchMode(false);
        ShowPage(ConvertPage);
    }

    private void UpdateConvertNavigation(bool active)
    {
        foreach (var (button, category, title, description) in conversionPages)
        {
            bool selected = active && category == conversionCategory;
            button.Tag = selected ? "Active" : null;
            if (!selected) continue;
            PageTitle.Text = title;
            PageDescription.Text = description;
        }
    }

    private sealed record ConvertDraft(string Input = "", string Output = "", MediaProfile? Profile = null,
        string Start = "", string Duration = "", string Filter = "", string Arguments = "", bool Overwrite = false,
        bool MoreOptions = false);
}
