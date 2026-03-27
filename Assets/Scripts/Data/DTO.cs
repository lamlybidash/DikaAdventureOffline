using System;

//DTO ----------------------------------------------------

[System.Serializable]
public class LoginRequest
{
    public string username;
    public string password;
}

[System.Serializable]
public class AuthResponse
{
    public string id;
    public string username;
    public string token;
}

[System.Serializable]
public class RegisterRequest
{
    public string username;
    public string password;
    public string email;
}


[System.Serializable]
public class PlayerDataReqest
{
    public string Id;
    public string DisplayName;
    public string AvatarName = "Icons_01";
    public int Sex;
}

[Serializable]
public class FriendRequest
{
    public string requestId;
    public string requesterId;
}

[System.Serializable]
public class DropResult
{
    public int itemDefId;
    public int quantity;
}

[System.Serializable]
class AddItemRequest
{
    public int defId;
    public int quantity;
}