using CommunityToolkit.Maui.Views; // Ensure this is imported for Expander if needed, usually mostly for XAML

namespace BCS23090013;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // This handles the click event from the "more" Label
    private void OnReadMoreClicked(object sender, EventArgs e)
    {
        // Toggle the Expander state
        BioExpander.IsExpanded = !BioExpander.IsExpanded;

        // Change the label text.
        // NOTE: The sender is a 'Label' now, not a 'Button'
        if (sender is Label label)
        {
            label.Text = BioExpander.IsExpanded ? "read less" : "more";
        }
    }
}