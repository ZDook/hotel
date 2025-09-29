@using(Html.BeginForm("Register", "Account", FormMethod.Post))
{
    < label > Логин:</ label >
    < input type = "text" name = "username" required />< br />

    < label > Пароль:</ label >
    < input type = "password" name = "password" required />< br />

    < label > Email:</ label >
    < input type = "email" name = "email" required />< br />

    < button type = "submit" > Зарегистрироваться </ button >
    @if(ViewBag.Error != null)
    {
        < p style = "color:red;" > @ViewBag.Error </ p >
    }
}