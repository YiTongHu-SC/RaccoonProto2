namespace UI
{
    public class AddCoinsUI : AddPropsUI
    {
        public override void SetItem(int itemId, ulong num)
        {
            Content.text = $"+{num}";
        }
    }
}