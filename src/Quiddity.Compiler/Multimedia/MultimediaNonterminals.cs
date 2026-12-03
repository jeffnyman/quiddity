// Ported from Inform 7, multimedia module: the registration of its nonterminals.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Multimedia;

/// <summary>
/// The nonterminals the multimedia module defines, registered with the words module as
/// upstream registers them (in the order of <c>Inweb_InC_register_nonterminals</c>).
/// The compositors (<c>XC</c>) and internal definitions (<c>XR</c>) are in the files of
/// the sections defining them.
/// </summary>
public sealed partial class MultimediaNonterminals
{
    /// <summary>The compilation the nonterminals belong to, once it exists.</summary>
    public CompilerModule? Module { get; set; }

    /// <summary><c>&lt;external-file-sentence-subject&gt;</c></summary>
    public Nonterminal ExternalFileSentenceSubject { get; private set; } = null!;

    /// <summary><c>&lt;external-file-name&gt;</c></summary>
    public Nonterminal ExternalFileName { get; private set; } = null!;

    /// <summary><c>&lt;external-file-owner&gt;</c></summary>
    public Nonterminal ExternalFileOwner { get; private set; } = null!;

    /// <summary><c>&lt;external-file-sentence-object&gt;</c></summary>
    public Nonterminal ExternalFileSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;new-file-sentence-object&gt;</c></summary>
    public Nonterminal NewFileSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;new-file-sentence-object-unarticled&gt;</c></summary>
    public Nonterminal NewFileSentenceObjectUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;nounphrase-external-file&gt;</c></summary>
    public Nonterminal NounphraseExternalFile { get; private set; } = null!;

    /// <summary><c>&lt;new-figure-sentence-object&gt;</c></summary>
    public Nonterminal NewFigureSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;new-figure-sentence-object-unarticled&gt;</c></summary>
    public Nonterminal NewFigureSentenceObjectUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;nounphrase-figure&gt;</c></summary>
    public Nonterminal NounphraseFigure { get; private set; } = null!;

    /// <summary><c>&lt;figure-sentence-object&gt;</c></summary>
    public Nonterminal FigureSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;figure-source&gt;</c></summary>
    public Nonterminal FigureSource { get; private set; } = null!;

    /// <summary><c>&lt;notable-figures&gt;</c></summary>
    public Nonterminal NotableFigures { get; private set; } = null!;

    /// <summary><c>&lt;new-sound-sentence-object&gt;</c></summary>
    public Nonterminal NewSoundSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;new-sound-sentence-object-unarticled&gt;</c></summary>
    public Nonterminal NewSoundSentenceObjectUnarticled { get; private set; } = null!;

    /// <summary><c>&lt;nounphrase-sound&gt;</c></summary>
    public Nonterminal NounphraseSound { get; private set; } = null!;

    /// <summary><c>&lt;sound-sentence-object&gt;</c></summary>
    public Nonterminal SoundSentenceObject { get; private set; } = null!;

    /// <summary><c>&lt;sound-source&gt;</c></summary>
    public Nonterminal SoundSource { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in upstream's order.</summary>
    public void Register(Nonterminals nts)
    {
        ExternalFileSentenceSubject = nts.RegisterNonterminal("<external-file-sentence-subject>", ExternalFileSentenceSubjectC);
        ExternalFileName = nts.RegisterNonterminal("<external-file-name>", ExternalFileNameC);
        ExternalFileOwner = nts.RegisterNonterminal("<external-file-owner>", ExternalFileOwnerC);
        ExternalFileSentenceObject = nts.RegisterNonterminal("<external-file-sentence-object>", ExternalFileSentenceObjectC);
        NewFileSentenceObject = nts.RegisterNonterminal("<new-file-sentence-object>", NewFileSentenceObjectC);
        NewFileSentenceObjectUnarticled = nts.RegisterNonterminal("<new-file-sentence-object-unarticled>", NewFileSentenceObjectUnarticledC);
        NounphraseExternalFile = nts.RegisterNonterminal("<nounphrase-external-file>", NounphraseExternalFileC);
        NewFigureSentenceObject = nts.RegisterNonterminal("<new-figure-sentence-object>", NewFigureSentenceObjectC);
        NewFigureSentenceObjectUnarticled = nts.RegisterNonterminal("<new-figure-sentence-object-unarticled>", NewFigureSentenceObjectUnarticledC);
        NounphraseFigure = nts.RegisterNonterminal("<nounphrase-figure>", NounphraseFigureC);
        FigureSentenceObject = nts.RegisterNonterminal("<figure-sentence-object>", FigureSentenceObjectC);
        FigureSource = nts.RegisterNonterminal("<figure-source>", FigureSourceC);
        NotableFigures = nts.RegisterNonterminal("<notable-figures>", NotableFiguresC);
        NewSoundSentenceObject = nts.RegisterNonterminal("<new-sound-sentence-object>", NewSoundSentenceObjectC);
        NewSoundSentenceObjectUnarticled = nts.RegisterNonterminal("<new-sound-sentence-object-unarticled>", NewSoundSentenceObjectUnarticledC);
        NounphraseSound = nts.RegisterNonterminal("<nounphrase-sound>", NounphraseSoundC);
        SoundSentenceObject = nts.RegisterNonterminal("<sound-sentence-object>", SoundSentenceObjectC);
        SoundSource = nts.RegisterNonterminal("<sound-source>", SoundSourceC);
    }
}
