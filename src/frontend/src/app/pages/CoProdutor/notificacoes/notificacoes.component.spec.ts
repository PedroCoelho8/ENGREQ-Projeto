import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NotificacoesComponent } from './notificacoes.component';
import { NotificacaoService } from '../../../services/notificacao.service';
import { MessageService } from 'primeng/api';
import { RouterTestingModule } from '@angular/router/testing';
import { of } from 'rxjs';

describe('NotificacoesComponent', () => {
  let component: NotificacoesComponent;
  let fixture: ComponentFixture<NotificacoesComponent>;
  let notificacaoService: NotificacaoService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RouterTestingModule],
      declarations: [NotificacoesComponent],
      providers: [
        NotificacaoService,
        MessageService,
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(NotificacoesComponent);
    component = fixture.componentInstance;
    notificacaoService = TestBed.inject(NotificacaoService);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load notificacoes on init', () => {
    const notificacoesMock = [
      { id: '1', title: 'Notificação 1', createdAt: '2025-01-01', message: 'Mensagem 1', isRead: false },
      { id: '2', title: 'Notificação 2', createdAt: '2025-01-02', message: 'Mensagem 2', isRead: true },
    ];
    spyOn(notificacaoService, 'getNotificacoes').and.returnValue(of(notificacoesMock));
    component.ngOnInit();
    expect(component.notificacoes).toEqual(notificacoesMock);
  });
});
