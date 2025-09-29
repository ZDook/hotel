@using(Html.BeginForm("Login", "Account", FormMethod.Post))
{
    < label > Логин:</ label >
    < input type = "text" name = "username" required />< br />

    < label > Пароль:</ label >
    < input type = "password" name = "password" required />< br />

    < button type = "submit" > Войти </ button >
    @if(ViewBag.Error != null)
    {
        < p style = "color:red;" > @ViewBag.Error </ p >
    }
}