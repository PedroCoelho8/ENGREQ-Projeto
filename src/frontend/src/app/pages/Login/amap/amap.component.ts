import { Component, OnInit } from '@angular/core';
import { TableModule } from 'primeng/table';
import { AmapModel } from '../../../models/amap.model';
import { AmapService } from '../../../services/amap.service';
import { MessageService } from 'primeng/api';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';

@Component({
  selector: 'app-amap',
  standalone: true,
  imports: [TableModule, ButtonModule, CardModule],
  templateUrl: './amap.component.html',
  styleUrl: './amap.component.scss'
})
export class AmapComponent implements OnInit {
  
  amaps!: AmapModel[];
  selectedAmap!: AmapModel;
  
  constructor(
    private amapService: AmapService,
    private messageService: MessageService,
    private router: Router
  ) {}

  async ngOnInit(): Promise<void> {
    var amaps = await this.getCurrentSubscriptionPeriod();

    if(amaps != undefined) {
      this.amaps = amaps;
    }
  }

  async getCurrentSubscriptionPeriod(): Promise<AmapModel[] | undefined> {
    try {
      return await firstValueFrom(this.amapService.getAmaps());
    } catch (error: any) {
      if (error.status === 404) {
        this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existe um periodo de subscrição ativo de momento' });
      } else {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao carregar periodo de subscrição' });
      }
      return undefined;
    }
  }

  selecionarAmap() {
    this.amapService.setAmapId(this.selectedAmap.id);
    this.navigateTo('login');
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }
}
