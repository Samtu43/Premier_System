$ErrorActionPreference = 'Stop'

$securePassword = Read-Host 'Enter the account password' -AsSecureString
$passwordPointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
$password = $null
$derive = $null

try {
    $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($passwordPointer)
    $salt = New-Object byte[] 16
    $random = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $random.GetBytes($salt) } finally { $random.Dispose() }

    $derive = [Security.Cryptography.Rfc2898DeriveBytes]::new(
        $password,
        $salt,
        120000,
        [Security.Cryptography.HashAlgorithmName]::SHA256
    )
    $hash = $derive.GetBytes(32)
    Write-Output ('PBKDF2-SHA256$120000${0}${1}' -f [Convert]::ToBase64String($salt), [Convert]::ToBase64String($hash))
}
finally {
    if ($derive) { $derive.Dispose() }
    if ($passwordPointer -ne [IntPtr]::Zero) { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($passwordPointer) }
    $password = $null
}
