import {NgModule} from '@angular/core';
import {NotificacoesComponent} from '../pages/CoProdutor/notificacoes/notificacoes.component';
import {CommonModule} from '@angular/common';
import {SelectButtonModule} from 'primeng/selectbutton';
import {TableModule} from 'primeng/table';
import { FormsModule } from '@angular/forms';
import {AppComponent} from '../app.component';
import {RouterModule} from '@angular/router';
import {BrowserModule} from '@angular/platform-browser';
import {MessageService} from 'primeng/api';
import {ButtonModule} from 'primeng/button';
import {DialogModule} from 'primeng/dialog';
import {SubscriptionPeriodModel} from './subscription-period.model';

@NgModule({
  declarations: [
    NotificacoesComponent,
  ],
  imports: [
    BrowserModule,
    SelectButtonModule,
    TableModule,
    FormsModule,
    RouterModule,
    ButtonModule,
    DialogModule,
    SelectButtonModule,
  ],
  providers: [MessageService],
})
export class NotificacoesModule { }

export interface NotificacaoModel {
  id: string;
  title: string;
  message: string;
  createdAt: string;
  isRead: boolean;
  userId: string;
  subscriptionPeriodId?: string;
}
