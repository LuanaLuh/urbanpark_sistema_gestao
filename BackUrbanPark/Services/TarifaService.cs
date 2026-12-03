using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backUrbanPark.Services
{
    public static class TarifaService
    {
        public static decimal calcularPagamento(int qtdDias, int qtdHoras, int qtdMinutos)
        {
            decimal valorTotal = 0;

            // Tarifa do banco de dados
            Tarifa? tarifaVigente = TarifaRepository.BuscarVigente();

            // horas incluidas (primeira hora) - 12 reais
            // Horas adicionais - 6 reais
            // Pernoite 35
            // diaria 50
         


            if (tarifaVigente != null)
            {

                // Calculo de diarias ---
                if (qtdDias >= 1)
                {
                    valorTotal += tarifaVigente.ValorDiaria * qtdDias;
                }


                if(qtdMinutos >= 15)
                {
                    valorTotal += tarifaVigente.ValorHoraAdicional;
                }


                // Calculo das horas
                if (qtdHoras>= 1)
                {
                    // Valor da primeira hora 
                    valorTotal += tarifaVigente.ValorInicial;

                    // Valor das horas adicionais
                    int horasAdicionais = qtdHoras - 1;

                    valorTotal += tarifaVigente.ValorHoraAdicional * horasAdicionais;
                }
            }



         return valorTotal;
        }
    }
}
