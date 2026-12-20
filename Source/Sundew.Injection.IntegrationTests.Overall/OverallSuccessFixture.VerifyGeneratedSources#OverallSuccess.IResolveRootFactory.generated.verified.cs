//HintName: OverallSuccess.IResolveRootFactory.generated.cs
#nullable enable
namespace OverallSuccess
{
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("Sundew.Injection.Generator", "{GeneratorVersion}")]
    [global::Sundew.Injection.Factory("InterfaceSingleInstancePerFactory", "CreateResolveRootUninitialized", "CreateMultipleImplementationForTypeResolverC")]
    public partial interface IResolveRootFactory : global::System.IDisposable, global::System.IAsyncDisposable, global::Sundew.Injection.IGeneratedFactory
    {
        [global::Sundew.Injection.IndirectFactoryTargetAttribute]
        global::System.Threading.Tasks.Task<global::OverallSuccess.IResolveRoot> CreateResolveRootAsync(
            global::System.Collections.Generic.IEnumerable<int> integers,
            int defaultItem,
            global::System.Func<global::OverallSuccess.RequiredInterface.IRequiredService> requiredService,
            global::OverallSuccess.RequiredInterface.RequiredParameter requiredParameter,
            global::OverallSuccess.SingleInstancePerRequest.IInjectableSingleInstancePerRequest? injectableSingleInstancePerRequest = default,
            global::OverallSuccess.InterfaceSegregationBindings.IInterfaceSegregation? interfaceSegregation = default);

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        [global::Sundew.Injection.BindableFactoryTargetAttribute]
        [global::Sundew.Injection.IndirectFactoryTargetAttribute]
        global::Sundew.Injection.Constructed<global::OverallSuccess.IResolveRoot> CreateResolveRootUninitialized(
            global::System.Collections.Generic.IEnumerable<int> integers,
            int defaultItem,
            global::System.Func<global::OverallSuccess.RequiredInterface.IRequiredService> requiredService,
            global::OverallSuccess.RequiredInterface.RequiredParameter requiredParameter,
            global::OverallSuccess.SingleInstancePerRequest.IInjectableSingleInstancePerRequest? injectableSingleInstancePerRequest = default,
            global::OverallSuccess.InterfaceSegregationBindings.IInterfaceSegregation? interfaceSegregation = default);

        void Dispose(global::OverallSuccess.IResolveRoot resolveRoot);

        global::System.Threading.Tasks.ValueTask DisposeAsync(global::OverallSuccess.IResolveRoot resolveRoot);
    }
}
