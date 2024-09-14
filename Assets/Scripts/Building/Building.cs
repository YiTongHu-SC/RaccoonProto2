namespace Raccoon.Core
{
    public class Building : Placeable
    {
        private IBuildingSetter _buildingSetter;

        protected override void Awake()
        {
            base.Awake();
            TryGetComponent(out _buildingSetter);
        }

        public override void SetItemData(int itemId)
        {
            base.SetItemData(itemId);
            _buildingSetter?.SetBuilding(itemId);
        }
    }
}