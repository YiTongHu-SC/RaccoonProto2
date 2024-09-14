using Raccoon.Ability;

namespace Raccoon.Core
{
    public interface IOnDoWork
    {
        public void SetOwner(WorkComponent workComponent);
        public void Execute();
        public void ResetComponent();
    }
}