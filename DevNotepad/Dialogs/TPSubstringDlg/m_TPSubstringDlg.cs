using DevNotepad.Core.TextTransformers;
using DevNotepad.Dialogs.TPBase;

namespace DevNotepad.Dialogs.TPSubstringDlg;

public class m_TPSubstringDlg : m_TPBase<SubstringTransformer, p_TPSubstringDlg>
{
    public override void Init(IParametrizedTextTransformer newTransformer, string[] newSource, TransformerEditContext newContext)
    {
        base.Init(newTransformer, newSource, newContext);
        UpdateBySelection();
    }

    public string Limit
    {
        get => Transformer.Limit;
        set => eventRaiser.Raise(() => Transformer.Limit = value, p_TPSubstringDlg.LimitChanged);
    }

    public SubstringType Type
    {
        get => Transformer.Type;
        set => eventRaiser.Raise(() =>
        {
            Transformer.Type = value;
            UpdateBySelection();
        }, p_TPSubstringDlg.TypeChanged);
    }

    public (int SelStart, int SelLength) Selection
    {
        get => Transformer.Selection;
        set => eventRaiser.Raise(() => Transformer.Selection = value, p_TPSubstringDlg.SelectionChanged);
    }

    private void UpdateBySelection()
    {
        if (context?.Selection == null) return;

        if (Transformer.Type != SubstringType.BySelection)
        {
            Limit = context?.Selection?.Text ?? string.Empty;
            return;
        }

        var sel = context?.Selection;
        if (sel == null)
        {
            var firstLine = source?.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(firstLine)) Limit = firstLine;
        }
        else
        {
            Limit = sel.Line;
            Selection = new(sel.Start, sel.Length);
        }
    }
}