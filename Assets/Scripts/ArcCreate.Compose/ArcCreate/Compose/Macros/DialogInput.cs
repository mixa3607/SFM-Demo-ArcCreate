using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EmmyDoc("Class for requesting input from user through a dialog.")]
	[MoonSharpUserData]
	[EmmyGroup("Macros")]
	public class DialogInput
	{
		public string DialogTitle { get; private set; }
	
		public DialogField[] DialogFields { get; private set; }
	
		[EmmyDoc("Create a dialog with the provided title.")]
		public static DialogInput WithTitle(string message)
		{
			DialogInput dialogInput = new DialogInput();
			dialogInput.DialogTitle = message;
			return dialogInput;
		}
	
		[EmmyDoc("Start the request. Returned value of each field is access through the key of the field.")]
		public MacroRequest RequestInput(DialogField[] fields)
		{
			DialogFields = fields;
			MacroRequest macroRequest = new MacroRequest();
			Services.Macros.CreateDialog(DialogTitle, fields, macroRequest);
			return macroRequest;
		}
	}
	
}