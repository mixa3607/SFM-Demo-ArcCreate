namespace ArcCreate.Compose.Components
{
	/// <summary>Contract for objects that receive a user-entered item name from SaveItemNameDialog, validating it and persisting the saved item.</summary>
	public interface IItemNameDialogConsumer
	{
		bool IsValidName(string value, out string reason);
	
		void SaveItem(string value);
	}
	
}