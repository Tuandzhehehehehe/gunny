namespace SqlDataProvider.Data

{
    public class UserMoonLightBoxInfo : DataObject
    {
        private int setterParameter;

        private int _ProxyParameter;

        private int m_QueueParameter;

        private int m_ReaderParameter;

        private bool m_ServiceParameter;

        private bool _RulesParameter;

        public int ID
        {
            get
            {
                return setterParameter;
            }
            set
            {
                setterParameter = value;
                _isDirty = true;
            }
        }

        public int UserID
        {
            get
            {
                return _ProxyParameter;
            }
            set
            {
                _ProxyParameter = value;
                _isDirty = true;
            }
        }

        public int TemplateID
        {
            get
            {
                return m_QueueParameter;
            }
            set
            {
                m_QueueParameter = value;
                _isDirty = true;
            }
        }

        public int Count
        {
            get
            {
                return m_ReaderParameter;
            }
            set
            {
                m_ReaderParameter = value;
                _isDirty = true;
            }
        }

        public bool IsBinds
        {
            get
            {
                return m_ServiceParameter;
            }
            set
            {
                m_ServiceParameter = value;
                _isDirty = true;
            }
        }

        public bool IsExist
        {
            get
            {
                return _RulesParameter;
            }
            set
            {
                _RulesParameter = value;
                _isDirty = true;
            }
        }
    }
}
