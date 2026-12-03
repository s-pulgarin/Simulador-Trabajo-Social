namespace TrabajoSocial.Domain
{
    public sealed class OperationSpec
    {
        public string Op { get; }
        public bool IsEffect { get; }
        public OperationTarget Target { get; }
        public OperationValue Value { get; }

        public OperationSpec(string op, bool isEffect, OperationTarget target, OperationValue value)
        {
            Op = op;
            IsEffect = isEffect;
            Target = target;
            Value = value;
        }
    }
}
