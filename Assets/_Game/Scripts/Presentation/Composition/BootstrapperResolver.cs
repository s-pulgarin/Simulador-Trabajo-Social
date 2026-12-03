namespace TrabajoSocial.Presentation.Composition
{
    public static class BootstrapperResolver
    {
        public static T Resolve<T>(T configured, T active) where T : class
        {
            return active ?? configured;
        }
    }
}
