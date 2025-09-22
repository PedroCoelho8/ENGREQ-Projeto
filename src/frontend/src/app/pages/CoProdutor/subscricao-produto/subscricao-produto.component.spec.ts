import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SubscricaoProdutoComponent } from './subscricao-produto.component';

describe('SubscricaoProdutoComponent', () => {
  let component: SubscricaoProdutoComponent;
  let fixture: ComponentFixture<SubscricaoProdutoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SubscricaoProdutoComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SubscricaoProdutoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
