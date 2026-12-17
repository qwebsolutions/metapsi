namespace Metapsi.Html;

//public class DependencyResolver : IDependencyResolver
//{
//    private readonly ResourceRepository resourceRepository;

//    public DependencyResolver(ResourceRepository resourceRepository)
//    {
//        this.resourceRepository = resourceRepository;
//    }

//    //public IInlineImport GetImport(IDependency dependency)
//    //{
//    //    var dependencyId = dependency.DependencyId;
//    //    if (resourceRepository.TryGetByDependencyId(dependencyId, out IResourceContent resourceContent))
//    //    {
//    //        if (resourceContent is IInlineImport inlineImport)
//    //        {
//    //            return inlineImport;
//    //        }
//    //        else throw new System.Exception("Dependency resolves to a resource that cannot be imported");
//    //    }
//    //    else
//    //    {
//    //        if (dependency is IInlineImport inlineImport)
//    //        {
//    //            return inlineImport;
//    //        }
//    //        else throw new System.Exception("Dependency cannot be imported");
//    //    }
//    //}

//    public IResourceContent GetResolvingResource(IDependency dependency)
//    {
//        if (this.resourceRepository.TryGetByDependencyId(dependency.DependencyId, out var resourceContent))
//        {
//            return resourceContent;
//        }
//        return null;
//    }
//}
