public class Customer
{
    #region Fields
    private int _id;
    private string _firstname;
    private string _lastname;
    #endregion


    #region Properties
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    public string FirstName
    {
        get { return _firstname; }
        set { _firstname = value; }
    }

    public string LastName
    {
        get { return _lastname; }
        set { _lastname = value; }

    }
    #endregion



    #region Methods
    public string GetFullName()
    {
        return this._firstname + " " + this._lastname;
    }
    #endregion


}