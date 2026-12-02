#pragma warning disable CS0612
#pragma warning disable CS0618

using System;
using System.Collections.Generic;
using System.Linq;
using Caffoa;
using Newtonsoft.Json.Linq;

namespace MoreAppBuilder.Implementation.Model.Resources {
    public static partial class Extensions {
        /// <summary>
        /// Replaces all fields with the data of the passed object
        /// </summary>
        public static void UpdateWithResourceUpload(this ResourceUpload item, ResourceUpload other, bool deepClone = true) {
            item.File = other.File;
            item.Name = other.Name;
            item.Shared = other.Shared;
            item.ImportFormat = other.ImportFormat;
        }
        
        /// <summary>
        /// Returns a new object of ResourceUpload with fileds filled from ResourceUpload. 
        /// if deepClone is set to false, a shallow copy will be created.
        /// </summary>
        public static ResourceUpload ToResourceUpload(this ResourceUpload other, bool deepClone = true) => new ResourceUpload() { 
            File = other.File,
            Name = other.Name,
            Shared = other.Shared,
            ImportFormat = other.ImportFormat
        };
        
        /// <summary>
        /// Selects the type ResourceUpload from a IQueryable<ResourceUpload>
        /// </summary>
        public static IQueryable<ResourceUpload> SelectAsResourceUpload(this IQueryable<ResourceUpload> query) => query.Select(other => new ResourceUpload() { 
            File = other.File,
            Name = other.Name,
            Shared = other.Shared,
            ImportFormat = other.ImportFormat
        });

        /// <summary>
        /// Replaces all fields with the data of the passed object
        /// </summary>
        public static void UpdateWithResource(this Resource item, Resource other, bool deepClone = true) {
            item.Id = other.Id;
            item.CustomerId = other.CustomerId;
            item.Name = other.Name;
            item.ContentType = other.ContentType;
            item.Shared = other.Shared;
        }
        
        /// <summary>
        /// Returns a new object of Resource with fileds filled from Resource. 
        /// if deepClone is set to false, a shallow copy will be created.
        /// </summary>
        public static Resource ToResource(this Resource other, bool deepClone = true) => new Resource() { 
            Id = other.Id,
            CustomerId = other.CustomerId,
            Name = other.Name,
            ContentType = other.ContentType,
            Shared = other.Shared
        };
        
        /// <summary>
        /// Selects the type Resource from a IQueryable<Resource>
        /// </summary>
        public static IQueryable<Resource> SelectAsResource(this IQueryable<Resource> query) => query.Select(other => new Resource() { 
            Id = other.Id,
            CustomerId = other.CustomerId,
            Name = other.Name,
            ContentType = other.ContentType,
            Shared = other.Shared
        });

        /// <summary>
        /// Replaces all fields with the data of the passed object
        /// </summary>
        public static void UpdateWithResourceMeta(this ResourceMeta item, ResourceMeta other, bool deepClone = true) {
            item.Name = other.Name;
            item.ContentType = other.ContentType;
        }
        
        /// <summary>
        /// Returns a new object of ResourceMeta with fileds filled from ResourceMeta. 
        /// if deepClone is set to false, a shallow copy will be created.
        /// </summary>
        public static ResourceMeta ToResourceMeta(this ResourceMeta other, bool deepClone = true) => new ResourceMeta() { 
            Name = other.Name,
            ContentType = other.ContentType
        };
        
        /// <summary>
        /// Selects the type ResourceMeta from a IQueryable<ResourceMeta>
        /// </summary>
        public static IQueryable<ResourceMeta> SelectAsResourceMeta(this IQueryable<ResourceMeta> query) => query.Select(other => new ResourceMeta() { 
            Name = other.Name,
            ContentType = other.ContentType
        });

        /// <summary>
        /// Replaces all fields with the data of the passed object
        /// </summary>
        public static void UpdateWithResourceListItem(this ResourceListItem item, ResourceListItem other, bool deepClone = true) {
            item.Id = other.Id;
            item.Length = other.Length;
            item.Meta = deepClone ? other.Meta?.ToResourceMeta() : other.Meta;
            item.SecureUri = other.SecureUri;
        }
        
        /// <summary>
        /// Returns a new object of ResourceListItem with fileds filled from ResourceListItem. 
        /// if deepClone is set to false, a shallow copy will be created.
        /// </summary>
        public static ResourceListItem ToResourceListItem(this ResourceListItem other, bool deepClone = true) => new ResourceListItem() { 
            Id = other.Id,
            Length = other.Length,
            Meta = deepClone ? other.Meta?.ToResourceMeta() : other.Meta,
            SecureUri = other.SecureUri
        };
        
        /// <summary>
        /// Selects the type ResourceListItem from a IQueryable<ResourceListItem>
        /// </summary>
        public static IQueryable<ResourceListItem> SelectAsResourceListItem(this IQueryable<ResourceListItem> query) => query.Select(other => new ResourceListItem() { 
            Id = other.Id,
            Length = other.Length,
            Meta = other.Meta,
            SecureUri = other.SecureUri
        });

        /// <summary>
        /// Replaces all fields with the data of the passed object
        /// </summary>
        public static void UpdateWithResourceUri(this ResourceUri item, ResourceUri other, bool deepClone = true) {
            item.SecureUri = other.SecureUri;
            item.ContentType = other.ContentType;
        }
        
        /// <summary>
        /// Returns a new object of ResourceUri with fileds filled from ResourceUri. 
        /// if deepClone is set to false, a shallow copy will be created.
        /// </summary>
        public static ResourceUri ToResourceUri(this ResourceUri other, bool deepClone = true) => new ResourceUri() { 
            SecureUri = other.SecureUri,
            ContentType = other.ContentType
        };
        
        /// <summary>
        /// Selects the type ResourceUri from a IQueryable<ResourceUri>
        /// </summary>
        public static IQueryable<ResourceUri> SelectAsResourceUri(this IQueryable<ResourceUri> query) => query.Select(other => new ResourceUri() { 
            SecureUri = other.SecureUri,
            ContentType = other.ContentType
        });

        /// <summary>
        /// Replaces all fields with the data of the passed object
        /// </summary>
        public static void UpdateWithRestPageableResources(this RestPageableResources item, RestPageableResources other, bool deepClone = true) {
            item.Content = deepClone ? other.Content?.Select(value=>value?.ToResourceListItem())?.ToList() : other.Content;
            item.Empty = other.Empty;
            item.First = other.First;
            item.Last = other.Last;
            item.Number = other.Number;
            item.NumberOfElements = other.NumberOfElements;
            item.Size = other.Size;
            item.TotalElements = other.TotalElements;
            item.TotalPages = other.TotalPages;
        }
        
        /// <summary>
        /// Returns a new object of RestPageableResources with fileds filled from RestPageableResources. 
        /// if deepClone is set to false, a shallow copy will be created.
        /// </summary>
        public static RestPageableResources ToRestPageableResources(this RestPageableResources other, bool deepClone = true) => new RestPageableResources() { 
            Content = deepClone ? other.Content?.Select(value=>value?.ToResourceListItem())?.ToList() : other.Content,
            Empty = other.Empty,
            First = other.First,
            Last = other.Last,
            Number = other.Number,
            NumberOfElements = other.NumberOfElements,
            Size = other.Size,
            TotalElements = other.TotalElements,
            TotalPages = other.TotalPages
        };
        
        /// <summary>
        /// Selects the type RestPageableResources from a IQueryable<RestPageableResources>
        /// </summary>
        public static IQueryable<RestPageableResources> SelectAsRestPageableResources(this IQueryable<RestPageableResources> query) => query.Select(other => new RestPageableResources() { 
            Content = other.Content,
            Empty = other.Empty,
            First = other.First,
            Last = other.Last,
            Number = other.Number,
            NumberOfElements = other.NumberOfElements,
            Size = other.Size,
            TotalElements = other.TotalElements,
            TotalPages = other.TotalPages
        });
    }
}
