using System;

namespace MauiAppCadastroEventos.Models
{
    public class Evento
    {
        public string Nome { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;

        // Mantemos como DateTime? para evitar os avisos de inicialização
        public DateTime? DataInicio { get; set; } = DateTime.Now;
        public DateTime? DataTermino { get; set; } = DateTime.Now;

        public int NumeroParticipantes { get; set; }
        public decimal CustoPorParticipante { get; set; }

        // SOLUÇÃO DO ERRO: Verificamos se há valor e usamos .Value
        public int DuracaoDias
        {
            get
            {
                if (DataTermino.HasValue && DataInicio.HasValue)
                {
                    // Subtrai os valores reais (DateTime) eliminando o erro de conversão
                    return (DataTermino.Value - DataInicio.Value).Days;
                }
                return 0;
            }
        }

        public decimal CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoPorParticipante;
            }
        }
    }
}