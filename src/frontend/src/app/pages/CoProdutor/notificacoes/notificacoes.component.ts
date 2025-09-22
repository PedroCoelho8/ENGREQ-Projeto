import { Component, OnInit } from '@angular/core';
import { NotificacaoService } from '../../../services/notificacao.service';
import { MessageService } from 'primeng/api';
import { Router } from '@angular/router';
import { NotificacaoModel } from '../../../models/notificacao.model';
import { SubscriptionPeriodService } from '../../../services/subscription-period.service';
import {SubscriptionPeriodModel} from '../../../models/subscription-period.model';
import { EntregaService } from '../../../services/entrega.service'; // Importe o serviço
import { LoginService } from '../../../services/login.service';

@Component({
    selector: 'app-notificacoes',
    templateUrl: './notificacoes.component.html',
    styleUrls: ['./notificacoes.component.scss']
})
export class NotificacoesComponent implements OnInit {
    notificacoes: NotificacaoModel[] = [];
    notificacoesAlteracao: NotificacaoModel[] = [];
    notificacoesSubscricao: NotificacaoModel[] = [];
  value: string = 'alteracao'; // Valor inicial para o p-selectButton
    options = [
        { label: 'Alterações de Entrega', value: 'alteracao' },
        { label: 'Criação de Período de Subscrição', value: 'subscricao' }
    ];

    // Variáveis para controle do dialog
    notificationDialogVisible: boolean = false;
    selectedNotification: NotificacaoModel | null = null;
    selectedSubscriptionPeriod: SubscriptionPeriodModel | null = null;
    parsedNotificationMessage: string = '';
    dataEntrega: string | null = null;

    constructor(
        private notificacaoService: NotificacaoService,
        private messageService: MessageService,
        private subscriptionPeriodService: SubscriptionPeriodService,
        private router: Router,
        private EntregaService: EntregaService,
        private loginService: LoginService
    ) {}

    ngOnInit(): void {
        this.carregarNotificacoes();

    }

    carregarNotificacoes(): void {
        this.notificacaoService.getNotificacoes().subscribe(
            (data) => {
                this.notificacoes = data;

              this.notificacoesAlteracao = this.notificacoes
                .filter(notificacao => notificacao.title === 'Alteração de Entrega' &&
                  notificacao.userId == this.loginService.logedCoprodutor!.id
                )
                .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime());

              if(this.loginService.logedCoprodutor == null) {
                this.notificacoesSubscricao = this.notificacoes
                .filter(notificacao => notificacao.title === 'Novo Período de Subscrição')
                .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime());
              }
            },
            (error) => {
                console.error('Erro ao carregar notificações', error);
                this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao carregar notificações' });
            }
        );

    }

    openNotificationDetails(notificacao: NotificacaoModel): void {
      this.selectedNotification = notificacao;
      this.notificationDialogVisible = true; // Abre o dialog


      if (this.selectedNotification.title == "Novo Período de Subscrição") {
        this.reformatSubscriptionMessage(this.selectedNotification.message);
      }else{
        this.reformatDeliveryChangeMessage(this.selectedNotification.message);
      }
    }

  reformatSubscriptionMessage(message: string): void {
    const regex = /(\d{2}\/\d{2}\/\d{4}) até (\d{2}\/\d{2}\/\d{4})\. As datas de entrega são as seguintes: (.*)/;
    const match = message.match(regex);

    if (match) {
      const startDate = match[1]; // Data de início
      const endDate = match[2]; // Data de fim
      const deliveryDates = match[3]; // Datas de entrega

      // Criar uma nova mensagem formatada com negrito e quebras de linha
      this.parsedNotificationMessage = `
            <p><strong>Foi criado um novo período de subscrição de</strong></p>
            <p><strong>Data de início:</strong> ${startDate}<br/>
            <strong>Data de fim:</strong> ${endDate}</p>
            <p><strong>As datas de entrega são as seguintes:</strong> ${deliveryDates}</p>
        `;
    } else {
      this.parsedNotificationMessage = message; // Se não encontrar o formato esperado, mantém a mensagem original
    }
  }

  reformatDeliveryChangeMessage(message: string): void {
    const regex = /A entrega com ID ([\w-]+) foi atualizada\. Alterações nos produtos: (.*)/;
    const match = message.match(regex);


    if (match) {
      const deliveryId = match[1]; // ID da entrega
      const productsChanges = match[2]; // Alterações nos produtos

      // Extraindo as alterações nos produtos
      const productChangesFormatted = this.formatProductChanges(productsChanges);

      // Agora criamos uma nova mensagem formatada
      this.parsedNotificationMessage = `
            <p><strong>Uma entrega foi atualizada.</strong></p>
            <p><strong>ID da entrega:</strong> ${deliveryId}</p>
            <p>${productChangesFormatted}</p>
            <p>Cumprimentos,<br/>AMAP</p>
        `;
    } else {
      this.parsedNotificationMessage = message; // Se não encontrar o formato esperado, mantém a mensagem original
    }
  }


// Função auxiliar para formatar as alterações nos produtos
  formatProductChanges(productsChanges: string): string {
    console.log('Products Changes:', productsChanges); // Depuração para verificar o conteúdo da mensagem

    // Dividindo a string por cada vírgula e filtrando entradas vazias
    const changes = productsChanges.split(',')
      .map(change => change.trim())
      .filter(change => change !== '' && change.indexOf('->') !== -1) // Verifica se contém a alteração de quantidade (->)
      .map(change => {
        console.log('Processing Change:', change); // Verificando cada mudança individual

        // Dividindo a parte do produto em produto e mudança
        const parts = change.split(':').map(part => part.trim());

        // Verificando se temos um formato válido de "Produto: quantidade antiga -> quantidade nova"
        if (parts.length === 2) {
          const productAndChanges = parts[1].split('->').map(subPart => subPart.trim());

          if (productAndChanges.length === 2) {
            const [oldQuantity, newQuantity] = productAndChanges;
            return `
            <p><strong>Produto:</strong> ${parts[0]},
            <strong>Quantidade antiga:</strong> ${oldQuantity},
            <strong>Nova quantidade:</strong> ${newQuantity}</p>`;
          }
        }

        // Se não for o formato esperado, retorna uma string vazia
        return '';
      })
      .filter(change => change !== '').join(''); // Remove entradas vazias

    console.log('Formatted Changes:', changes); // Verificando o resultado final

    return changes;
  }






  onValueChange(event: any): void {
        console.log('Valor selecionado:', event);
    }
}
