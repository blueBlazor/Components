namespace GridComponent.Components.ButtonComp.States
{
    public class ButtonState
    {
        public bool IsLoading { get; private set; }

        public bool IsDisabled { get; private set; }

        public bool IsBusy =>
            IsLoading || IsDisabled;

        public bool CanClick =>
            !IsLoading && !IsDisabled;

        public void SetDisabled(bool disabled)
        {
            IsDisabled = disabled;
        }

        public void StartLoading()
        {
            IsLoading = true;
        }

        public void StopLoading()
        {
            IsLoading = false;
        }

        public void Reset()
        {
            IsLoading = false;
            IsDisabled = false;
        }
    }
}
