using System;

using Rive.Host;

namespace Rive
{
    /// <summary>
    /// A view model instance property that holds a string.
    /// </summary>
    public sealed class ViewModelInstanceStringProperty : ViewModelInstancePrimitiveProperty<string>
    {
        private readonly ViewModelNative.ValueReader<string> m_read;
        private CachedString m_last;

        internal ViewModelInstanceStringProperty(ViewModelInstance parentInstance, string name, int slot) : base(parentInstance, name, slot)
        {
            m_read = ReadValue;
        }

        private string ReadValue(ref PayloadReader reader)
        {
            return reader.String(ref m_last);
        }

        internal override string FromValue(in PropertyValue value) => value.Text;

        public override string Value
        {
            get
            {
                ThrowIfOwnerDisposed();
                // Reuses the last string while it hasn't changed, avoiding
                // another string allocation when polling.
                return ReadNative(m_read, string.Empty);
            }
            set
            {
                ThrowIfOwnerDisposed();
#if UNITY_EDITOR
                TrackSet($"\"{value}\"");
#endif
                WriteNative(0f, 0, value ?? string.Empty);
            }
        }
    }
}
