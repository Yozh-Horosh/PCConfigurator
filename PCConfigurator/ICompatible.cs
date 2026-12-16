namespace PCConfigurator
{
    public interface ICompatible
    {
        public virtual bool IsCompatibleWith(Component other, out string errormessage)
        {
            errormessage = string.Empty;
            return true;
        }
    }
}
