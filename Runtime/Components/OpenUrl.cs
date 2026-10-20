using System;
using UnityEngine;
using UnityEngine.Assertions;

namespace leoschweiger.Core.Components
{
    public class OpenUrl : MonoBehaviour
    {
        [SerializeField]
        private string url;

        void Awake()
        {
            Assert.IsTrue(IsValidHttpUrl(url), "Not a valid url");
        }

        private static bool IsValidHttpUrl(string value)
        {
            return Uri.TryCreate(value, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        public void Open() => Application.OpenURL(url);
    }
}
