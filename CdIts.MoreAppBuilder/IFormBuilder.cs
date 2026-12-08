using MoreAppBuilder.Implementation;

namespace MoreAppBuilder;

public interface IFormContainer
{
    IHtmlElement AddHtml(string data);
    IHtmlElement AddCard(CardType type, string title, string[] lines);
    
    IHtmlElement AddHtmlSection(string title, string singleLine, HeaderElementSize size = HeaderElementSize.H3);
    IHtmlElement AddHtmlSection(string title, HeaderElementSize size, params string[] lines);
    IHtmlElement AddHtmlSection(string title, params string[] lines);
    [Obsolete("Use AddImage(IResource) with a resource from MoreAppService.EnsureResourceAsync")]
    IImageElement AddImage(string resourceId);
    IImageElement AddImage(IResource resource);
    ILabelElement AddLabel(string data);
    IHeaderElement AddHeader(string data, HeaderElementSize size = HeaderElementSize.H2);
    ILookupElement AddLookup(string id, string label);
    IRadioElement AddRadio(string id, string label);
    ISignatureElement AddSignature(string id, string label);
    ISliderElement AddSlider(string id, string label);
    ISearchElement AddSearch(string id, string label, IDataSource dataSource);
    IPhotoElement AddPhoto(string id, string label);
    IFileElement AddFile(string id, string label);
    IBarcodeScannerElement AddBarcodeScanner(string id, string label);
    ICheckboxItem AddCheckbox(string id, string label);
    IDateElement AddDate(string id, string label);
    ITimeElement AddTime(string id, string label);
    IDateTimeElement AddDateTime(string id, string label);
    IEmailElement AddEmail(string id, string label);
    INumberElement AddNumber(string id, string label);
    IPhoneElement AddPhone(string id, string label);
    ITextElement AddText(string id, string label);
    ITextAreaElement AddTextArea(string id, string label);
    ISubFormElement AddSubForm(string id, string label);
    IDrawingElement AddDrawing(string id, string label);
    ILocation AddLocation(string id, string label);
    IReadOnlyText AddReadOnlyText(string id, string label);
    ITimeCalculation AddTimeCalculation(string id, string label, IDateTimeElement start, IDateTimeElement end);
    ITimeCalculation AddTimeCalculation(string id, string label, ITimeElement start, ITimeElement end);
    ICatalogueItem AddCatalogue(string id, string label, IDataSource dataSource);
    IRatingElement AddRating(string id, string label);
    ISmileyElement AddSmiley(string id, string label);
}

public interface IMultiLangFormContainer
{
    IHtmlElement AddHtmlById(string id);
    IHtmlElement AddHtmlSectionById(string id, HeaderElementSize size = HeaderElementSize.H3);
    IHtmlElement AddCardById(CardType type, string id);
    ILabelElement AddLabelById(string id);
    IHeaderElement AddHeaderById(string id, HeaderElementSize size = HeaderElementSize.H2);
    IMultiLangLookupElement AddLookup(string id);
    IMultiLangRadioElement AddRadio(string id);
    ISignatureElement AddSignature(string id);
    ISliderElement AddSlider(string id);
    ISearchElement AddSearch(string id, IDataSource dataSource);
    IPhotoElement AddPhoto(string id);
    IFileElement AddFile(string id);
    IBarcodeScannerElement AddBarcodeScanner(string id);
    ICheckboxItem AddCheckbox(string id);
    IDateElement AddDate(string id);
    ITimeElement AddTime(string id);
    IDateTimeElement AddDateTime(string id);
    IEmailElement AddEmail(string id);
    INumberElement AddNumber(string id);
    IPhoneElement AddPhone(string id);
    ITextElement AddText(string id);
    ITextAreaElement AddTextArea(string id);

    /// <param name="id">The id from the language file</param>
    /// <param name="prefixMode"></param>
    /// <returns></returns>
    IMultiLangSubFormElement AddSubForm(string id, LangPrefixMode prefixMode = LangPrefixMode.FullPrefix);
    IDrawingElement AddDrawing(string id);
    ILocation AddLocation(string id);
    IReadOnlyText AddReadOnlyText(string id);
    ITimeCalculation AddTimeCalculation(string id, IDateTimeElement start, IDateTimeElement end);
    ITimeCalculation AddTimeCalculation(string id, ITimeElement start, ITimeElement end);
    ICatalogueItem AddCatalogue(string id, IDataSource dataSource);
    IRatingElement AddRating(string id);
    ISmileyElement AddSmiley(string id);
    string GetTitleForCurrentLanguage(string fieldName);
    string GetDescForCurrentLanguage(string fieldName);
    string GetOptionForCurrentLanguage(string fieldName, string option);
}

public interface IFormBuilder : IFormContainer
{
    IFormBuilder Tag(string tag);
    [Obsolete("Use Icon(MoreAppIcon)")]
    IFormBuilder Icon(string icon);
    IFormBuilder Icon(MoreAppIcon icon);
    IFormBuilder InAppDescription(string inAppDesc);
    IFormBuilder Name(string label);
    Task<IFormInfo> BuildAsync(bool removeDrafts = true);
    string GetHash();
    string CreateOpenApiSpec();
    IFormBuilder Description(string desc);
    IFormBuilder AddToGroup(params IGroup[] group);
    IFormBuilder FolderPosition(int position);
    IFormBuilder DefaultPhotoQualityBest();
    IFormBuilder DefaultPhotoQualityHigh();
    IFormBuilder DefaultPhotoQualityFast();
    IFormBuilder DefaultAllowPhotoDeviceSelection();
    IFormBuilder DefaultDisallowPhotoDeviceSelection();
    /// <summary>
    /// removes the FormUser right from all groups that where not included with AddGroup
    /// </summary>
    IFormBuilder RemoveGrantsNotIncluded();

    /// <summary>
    /// removes all previously added groups
    /// </summary>
    IFormBuilder ClearGroups();

}

public interface IMultiLangFormBuilder : IFormContainer, IMultiLangFormContainer
{
    IMultiLangFormBuilder Name(string name);
    IMultiLangFormBuilder Tag(string tag);
    [Obsolete("Use Icon(MoreAppIcon)")]
    IMultiLangFormBuilder Icon(string icon);
    IMultiLangFormBuilder Icon(MoreAppIcon icon);
    IMultiLangFormBuilder InAppDescription(string inAppDesc);
    Task<IFormInfo> BuildAsync(bool removeDrafts = true);
    string GetHash();
    string CreateOpenApiSpec();
    IMultiLangFormBuilder AddToGroup(params IGroup[] group);
    IMultiLangFormBuilder FolderPosition(int position);
    public string Language { get; }
    IMultiLangFormBuilder DefaultPhotoQualityHigh();
    IMultiLangFormBuilder DefaultPhotoQualityBest();
    IMultiLangFormBuilder DefaultPhotoQualityFast();
    IMultiLangFormBuilder DefaultAllowPhotoDeviceSelection();
    IMultiLangFormBuilder DefaultDisallowPhotoDeviceSelection();
    
    /// <summary>
    /// removes the FormUser right from all groups that where not included with AddGroup
    /// </summary>
    IMultiLangFormBuilder RemoveGrantsNotIncluded();

    /// <summary>
    /// removes all previously added groups
    /// </summary>
    IMultiLangFormBuilder ClearGroups();
}



public interface IFormInfo
{
    string Id { get; }
    string Name { get; }
    string Label { get; }
    IReadOnlyCollection<string> Tags { get; }
}