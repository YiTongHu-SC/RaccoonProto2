namespace UI
{
    public class AddCoinsUI : AddPropsUI
    {
        public override void SetItem(int itemId, int num)
        {
            Content.text = $"+{num}";
        }
    }
}