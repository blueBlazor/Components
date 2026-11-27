using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaComponents.Media
{
    public sealed class MediaSource
    {
        /// <summary>
        /// Source URL for video/audio.
        /// </summary>
        public string? Src { get; set; }

        /// <summary>
        /// Source set for images.
        /// </summary>
        public string? SrcSet { get; set; }

        /// <summary>
        /// Optional media query.
        /// Example: (min-width: 768px)
        /// </summary>
        public string? Media { get; set; }

        /// <summary>
        /// MIME type.
        /// Example: image/webp, video/mp4, audio/mpeg.
        /// </summary>
        public string? Type { get; set; }
    }
}
