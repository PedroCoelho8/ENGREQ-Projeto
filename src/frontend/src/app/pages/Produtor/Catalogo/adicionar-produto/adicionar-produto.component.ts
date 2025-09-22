import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProdutorService } from '../../../../services/produtor.service';
import { MessageService } from 'primeng/api';
import { Router } from '@angular/router';
import { CatalogoService } from '../../../../services/catalogo.service';
import { LoginService } from '../../../../services/login.service';
import { MultiSelectModule } from 'primeng/multiselect';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { DropdownModule } from 'primeng/dropdown';
import { CardModule } from 'primeng/card';
import { InputNumberModule } from 'primeng/inputnumber';
import { InputTextModule } from 'primeng/inputtext';
@Component({
  selector: 'app-adicionar-produto',
  standalone: true,
  imports: [MultiSelectModule, FormsModule,
      ReactiveFormsModule, CommonModule,
      ButtonModule, DropdownModule,
      CardModule, InputNumberModule,
      InputTextModule],
  templateUrl: './adicionar-produto.component.html',
  styleUrl: './adicionar-produto.component.scss'
})
export class AdicionarProdutoComponent implements OnInit {
  produtoForm!: FormGroup;
  catalogoId!: string;

  constructor(private fb: FormBuilder,
    private produtorService: ProdutorService,
    private catalogoService: CatalogoService,
    private loginService: LoginService,
    private messageService: MessageService,
    private router: Router
  ) {
    this.produtoForm = this.fb.group({
      nome: ['', Validators.required],
      descricao: ['', Validators.required],
      preco: [null, [Validators.required, Validators.min(0)]],
      unidadeMedida: ['', Validators.required],
    });
  }

  ngOnInit(): void {
    this.produtorService.getCatalogo(this.loginService.logedProdutor!.id).subscribe({
      next: (response) => {
        this.catalogoId = response.id;
      },
      error: (error) => {
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao fazer login' });
      },
    });
  }

  criarProduto() {
    const formData = {...this.produtoForm.value};

      this.catalogoService.createProduto(this.catalogoId,formData).subscribe({
        next: (response) => {
          this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Cabaz de produtos criado com sucesso' });
          this.navigateTo('catalogo');
        },
        error: (error) => {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao criar cabaz de produtos' });
        },
      });
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = () => {
        this.produtoForm.patchValue({
          fotografia: reader.result?.toString().split(',')[1], // Salva como Base64
        });
      };
      reader.readAsDataURL(file);
    }
  }
}
