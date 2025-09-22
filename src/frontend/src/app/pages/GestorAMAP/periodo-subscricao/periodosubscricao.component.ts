import { Component } from '@angular/core';
import { SubscriptionPeriodModel } from '../../../models/subscription-period.model';
import { SubscriptionPeriodService } from '../../../services/subscription-period.service';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { CalendarModule } from 'primeng/calendar';
import { FormGroup,FormBuilder,Validators,ReactiveFormsModule, FormsModule } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { AmapService } from '../../../services/amap.service';

@Component({
  selector: 'periodo-subscricao',
  standalone: true,
  imports: [
    TableModule, ButtonModule, DialogModule,
    CalendarModule,ReactiveFormsModule,FormsModule
  ],
  templateUrl: './periodosubscricao.component.html',
  styleUrl: './periodosubscricao.component.scss'
})
export class PeriodoSubscricaoComponent {

  periods!: SubscriptionPeriodModel[];
  deliveryDates!: string[];
  selectedSubscriptionPeriod!: SubscriptionPeriodModel;
  selectedDeliveryDate: Date | undefined;
  deliveryDatesDialogVisible: boolean = false;
  createPeriodDialogVisible: boolean = false;
  periodForm!: FormGroup;
  startDate: Date | undefined;
  endDate: Date | undefined;
  deliveryDate: Date | undefined;

  constructor(
    private subscriptionPeriodService: SubscriptionPeriodService,
    private fb: FormBuilder,
    private messageService: MessageService,
    private amapService: AmapService
  ) {
    this.deliveryDates = [];
  }

  ngOnInit() {
    this.refreshPeriods();

    this.periodForm = this.fb.group({
      startDate: [null, Validators.required],  // start date is required
      endDate: [null, Validators.required],     // end date is required
      deliveryDates: [null, [Validators.required, Validators.minLength(1)]], // delivery dates is required and minimum length is 1
      amapId: [null]
    });
  }

  refreshPeriods() {
    this.subscriptionPeriodService.getSubscriptionPeriods(this.amapService.amapId).subscribe({
      next: (data) => {
        this.periods = data
        
      },
      error: (error) => {
        if(error.status === 404) {
          this.messageService.add({ severity: 'warn', summary: 'Atenção', detail: 'Não existem periodos de subscrição de momento' });
        } else {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar periodos de subscrição' });
        }
      },
    });
  }

  showDialog() {
    this.createPeriodDialogVisible = true;
  }

  createPeriod() {
    if (this.periodForm.valid) {
      const formData = {...this.periodForm.value};

      // Convert dates to 'yyyy-MM-dd' format before sending to the backend
      if (formData.startDate) {
        formData.startDate = this.convertDateToISO(formData.startDate);
      }
      if (formData.endDate) {
        formData.endDate = this.convertDateToISO(formData.endDate);
      }

      formData.deliveryDates = this.deliveryDates;
      formData.amapId = this.amapService.amapId;

      this.subscriptionPeriodService.createPeriod(formData).subscribe({
        next: (response) => {
          this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Periodo de subscrição criado com sucesso' });
        },
        error: (error) => {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao criar periodo de subscrição' });
        },
      });
    }

    this.periodForm.reset();
  }

  onCreatePeriodDialogClose(): void {
    this.periodForm.reset();
    this.deliveryDates = [];
  }

  convertDateToISO(date: Date): string {
    const d = new Date(date);
  
    const year = d.getFullYear();
    const month = (d.getMonth() + 1).toString().padStart(2, '0'); // Get month (0-11), so add 1
    const day = d.getDate().toString().padStart(2, '0'); // Get day (1-31)
  
    return `${year}-${month}-${day}`;
  }

  updateDeliveryDatesList() {
    if(this.selectedDeliveryDate) {
      this.deliveryDates.push(this.convertDateToISO(this.selectedDeliveryDate)); // Update selected object list
      this.selectedDeliveryDate = undefined;
      this.periodForm.patchValue({
        "deliveryDates": this.deliveryDates
      });
    }
  }
}
