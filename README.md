# farah_web

## SMTP email configuration

The API registers an SMTP-backed Identity email sender for password-reset messages. Configure these values through environment variables or another secure configuration provider:

- `Email__Smtp__Host` (required)
- `Email__Smtp__FromAddress` (required)
- `Email__Smtp__Port` (optional; defaults to `587`)
- `Email__Smtp__EnableSsl` (optional; defaults to `true`)
- `Email__Smtp__Username` and `Email__Smtp__Password` (optional; set both when the SMTP server requires authentication)

Do not commit SMTP credentials to source control.dotnet user-secrets set "Email:Smtp:FromAddress" "عنوانك@gmail.com" --project ".\FarahProject\FarahProject.Api.csproj"
dotnet user-secrets set "Email:Smtp:Username" "عنوانك@gmail.com" --project ".\FarahProject\FarahProject.Api.csproj"
dotnet user-secrets set "Email:Smtp:Password" "App Password" --project ".\FarahProject\FarahProject.Api.csproj"