using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Application.Services.Models
{
    public enum ThumbnailCommandType
    {
        Unknown,
        Avatar_R15_Action,
        Avatar_R15_Standard,
        AvatarAnimation,
        BodyPart,
        Closeup,
        Decal,
        Gear,
        Hat,
        Head,
        Mesh,
        MeshPart,
        Model,
        Package,
        Pants,
        Place,
        Shirt,
        AnimationManifest,
        Face,
        AnimationSilhouette,
        TexturePack
    }

    public static class ThumbnailCommandTypeExtensions
    {
        public static string[] GetArgument(this ThumbnailCommandType type, long id)
        {
            return type switch // to do complete this
            {
                ThumbnailCommandType.Unknown => [],
                ThumbnailCommandType.Avatar_R15_Action => [],
                ThumbnailCommandType.Avatar_R15_Standard => [],
                ThumbnailCommandType.AvatarAnimation => [],
                ThumbnailCommandType.BodyPart => [],
                ThumbnailCommandType.Closeup => ["https://origami.fyi", $"https://origami.fyi/v1/avatar-fetch?userId={id}", "PNG", "300", "300", "True", "30", "100", "0", "0"],
                ThumbnailCommandType.Decal => [],
                ThumbnailCommandType.Gear => [],
                ThumbnailCommandType.Hat => [],
                ThumbnailCommandType.Head => [],
                ThumbnailCommandType.Mesh => [],
                ThumbnailCommandType.MeshPart => [],
                ThumbnailCommandType.Model => [],
                ThumbnailCommandType.Package => [],
                ThumbnailCommandType.Pants => [],
                ThumbnailCommandType.Place => [],
                ThumbnailCommandType.Shirt => [],
                ThumbnailCommandType.AnimationManifest => [],
                ThumbnailCommandType.Face => [],
                ThumbnailCommandType.AnimationSilhouette => [],
                ThumbnailCommandType.TexturePack => [],
                _ => []
            };
        }
    }
}
