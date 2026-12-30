using System;
using System.Security.Cryptography;

namespace SistemaBancarioSimples.Helpers
{
    // Guarda a senha no formato PBKDF2$iteracoes$salt$hash.
    // O salt é sorteado para cada usuário, então duas senhas iguais geram textos diferentes.
    public static class SenhaHelper
    {
        private const string Prefixo = "PBKDF2";
        private const int Iteracoes = 600_000;
        private const int TamanhoSalt = 16;
        private const int TamanhoHash = 32;

        public static string GerarHash(string senha)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(TamanhoSalt);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, Iteracoes, HashAlgorithmName.SHA256, TamanhoHash);
            return $"{Prefixo}${Iteracoes}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool EstaEmHash(string valorSalvo)
        {
            return valorSalvo.StartsWith(Prefixo + "$");
        }

        public static bool Conferir(string senha, string valorSalvo)
        {
            string[] partes = valorSalvo.Split('$');
            if (partes.Length != 4 || partes[0] != Prefixo) return false;

            int iteracoes = int.Parse(partes[1]);
            byte[] salt = Convert.FromBase64String(partes[2]);
            byte[] hashSalvo = Convert.FromBase64String(partes[3]);
            byte[] hashDigitado = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, hashSalvo.Length);

            return CryptographicOperations.FixedTimeEquals(hashDigitado, hashSalvo);
        }
    }
}
