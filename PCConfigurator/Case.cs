namespace PCConfigurator
{
    public class Case : Component
    {
        public string FormFactor { get; init; }

        public Case(string name, decimal price, string formfactor) : base(name, price)
        {
            FormFactor = formfactor;
        }
        private int TranslateFormFactor(string formfactor)
        {
            {
                if (formfactor == "Mini-ITX") return 1;
                if (formfactor == "Micro-ATX") return 2;
                if (formfactor == "Standart-ATX") return 3;
                return 0;
            }
        }
        public override string GetCharacteristics()
        {
            return $"Форм-фактор: {FormFactor}";
        }
        public override bool IsCompatibleWith(Component other, out string errormessage)
        {
            errormessage = string.Empty;
            if (other is Motherboard motherboard)
            {
                if (TranslateFormFactor(FormFactor) < TranslateFormFactor(motherboard.FormFactor))
                {
                    errormessage = $"Форм-фактор корпуса ({FormFactor}) не совпадает с форм-фактором материнской платы ({motherboard.FormFactor})";
                    return false;
                }
            }
            return true;
        }
    }
}
