import { Component, OnInit } from "@angular/core";
import { FormsModule, ReactiveFormsModule, FormGroup, FormBuilder, Validators } from "@angular/forms";
import { MessageService } from "primeng/api";
import { ButtonModule } from "primeng/button";
import { CalendarModule } from "primeng/calendar";
import { DialogModule } from "primeng/dialog";
import { MultiSelectModule } from "primeng/multiselect";
import { TableModule } from "primeng/table";
import { CabazModel } from "../../../../models/cabaz.model";
import { ProdutoModel } from "../../../../models/produto.model";
import { CatalogoService } from "../../../../services/catalogo.service";
import { CommonModule } from "@angular/common";
import { Router } from "@angular/router";

@Component({
  selector: 'app-catalogo',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    TableModule,
    ButtonModule,
    CalendarModule,
    DialogModule,
    MultiSelectModule
  ],
  templateUrl: './catalogo.component.html',
  styleUrl: './catalogo.component.scss',
})
export class CatalogoComponent implements OnInit {
  products!: ProdutoModel[];
  cabazes!: CabazModel[]; // Adicionada propriedade cabazes
  selectedProduct!: ProdutoModel;
  createProductDialogVisible: boolean = false;
  createCabazDialogVisible: boolean = false;
  productForm!: FormGroup;
  cabazForm!: FormGroup;
  catalogoId: string = '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab';
  produtoId!: string;
  addProductsToCabazDialogVisible: boolean = false;
  addProductsToCabazForm!: FormGroup;
  selectedCabaz!: CabazModel;
  editProductDialogVisible: boolean = false;
  editProductForm!: FormGroup;
  editPreviewImage: string | null = null;
  selectedProductToEdit!: ProdutoModel;

  cabazProdutos!: ProdutoModel[];
  cabazProdutosDialogVisible: boolean = false;

  constructor(
    private catalogoService: CatalogoService,
    private fb: FormBuilder,
    private messageService: MessageService,
    private router: Router
  ) {}

  ngOnInit() {
    this.refreshProducts();
    this.refreshCabazes(); // Atualiza a lista de cabazes ao iniciar o componente
    this.addProductsToCabazForm = this.fb.group({
      produtos: [[], Validators.required],
    });

    this.productForm = this.fb.group({
      nome: ['', Validators.required],
      descricao: ['', Validators.required],
      preco: [null, [Validators.required, Validators.min(0)]],
      unidadeMedida: ['', Validators.required]
      // fotografia: [null]
    });

    this.cabazForm = this.fb.group({
      nome: ['', Validators.required],
      descricao: ['', Validators.required],
      preco: [null, [Validators.required, Validators.min(0)]],
      produtos: [[], Validators.required],
    });

    this.editProductForm = this.fb.group({
      nome: ['', Validators.required],
      descricao: ['', Validators.required],
      preco: [null, [Validators.required, Validators.min(0)]],
      unidadeMedida: ['', Validators.required],
      fotografia: [null],
    });
  }

  // Método para buscar produtos
  refreshProducts() {
    this.catalogoService.getProdutos(this.catalogoId).subscribe({
      next: (data) => {
        this.products = data;
      },
      error: (error) => {
        console.error('Error fetching products:', error);
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar produtos do catálogo' });
      },
    });
  }

  // Método para buscar cabazes
  refreshCabazes() {
    this.catalogoService.getCabazes(this.catalogoId).subscribe({
      next: (data) => {
        console.log(data);
        this.cabazes = data;
      },
      error: (error) => {
        console.error('Error fetching cabazes:', error);
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao recarregar cabazes do catálogo' });
      },
    });
  }

  showCreateProductDialog() {
    this.createProductDialogVisible = true;
  }

  adicionarProduto() {
    if (this.productForm.valid) {
      const formData = { ...this.productForm.value };

      this.catalogoService.createProduto(this.catalogoId, formData).subscribe({
        next: (response) => {
          this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Produto criado com sucesso' });
          this.refreshProducts();
        },
        error: (error) => {
          this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao criar produto' });
        },
      });

      this.productForm.reset();
      this.createProductDialogVisible = false;
    }
  }

  showCreateCabazDialog() {
    this.createCabazDialogVisible = true;
  }

  adicionarCabaz() {
    // if (this.cabazForm.valid) {
    //   const formData = { ...this.cabazForm.value };

    //   this.catalogoService.createCabaz(this.catalogoId, formData).subscribe({
    //     next: (response) => {
    //       this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Cabaz criado com sucesso' });
    //       this.refreshCabazes(); // Atualiza os cabazes após criar
    //     },
    //     error: (error) => {
    //       this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao criar cabaz' });
    //     },
    //   });

    //   this.cabazForm.reset();
    //   this.createCabazDialogVisible = false;
    // }
  }

  onCreateProductDialogClose(): void {
    this.productForm.reset();
  }

  onCreateCabazDialogClose(): void {
    this.cabazForm.reset();
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = () => {
        this.productForm.patchValue({
          fotografia: reader.result?.toString().split(',')[1], // Salva como Base64
        });
      };
      reader.readAsDataURL(file);
    }
  }

  deleteProduct(product: ProdutoModel) {
    this.catalogoService.deleteProduto(this.catalogoId, product.id).subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Produto removido com sucesso' });
        this.refreshProducts();
      },
      error: (error) => {
        console.error('Erro ao remover produto', error);
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao remover produto' });
      },
    });
  }

  deleteCabaz(cabaz: CabazModel) {
    this.catalogoService.deleteCabaz(this.catalogoId, cabaz.id).subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Cabaz removido com sucesso' });
        this.refreshCabazes();
      },
      error: (error) => {
        console.error('Erro ao remover cabaz', error);
        this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao remover cabaz' });
      },
    });
  }

  // Exibe o diálogo para adicionar produtos a um cabaz
showAddProductsToCabazDialog(cabaz: CabazModel) {
  this.selectedCabaz = cabaz;
  this.addProductsToCabazDialogVisible = true;
}

// Fecha o diálogo
onAddProductsToCabazDialogClose() {
  this.addProductsToCabazForm.reset();
}

  // Adiciona os produtos ao cabaz
addProductsToCabaz() {
  const selectedProducts = this.addProductsToCabazForm.value.produtos;

  this.catalogoService.addProdutoToCabaz(this.catalogoId, this.selectedCabaz.id, selectedProducts).subscribe({
    next: () => {
      this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Produtos adicionados ao cabaz com sucesso' });
      this.refreshCabazes();
      this.addProductsToCabazDialogVisible = false;
    },
    error: (error) => {
      console.error('Erro ao adicionar produtos ao cabaz', error);
      this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao adicionar produtos ao cabaz' });
    },
  });
}

// Exibe o diálogo para editar produto
showEditProductDialog(product: ProdutoModel) {
  this.selectedProductToEdit = product;
  this.editProductForm.patchValue(product);
  // this.editPreviewImage = product.fotografia ? `data:image/jpeg;base64,${product.fotografia}` : null;
  this.editProductDialogVisible = true;
}

// Fecha o diálogo
onEditProductDialogClose() {
  this.editProductForm.reset();
  this.editPreviewImage = null;
}

// Atualiza o produto no catálogo
updateProduct() {
  const updatedProduct = { ...this.selectedProductToEdit, ...this.editProductForm.value };

  this.catalogoService.updateProduto(this.catalogoId, this.produtoId, updatedProduct).subscribe({
    next: () => {
      this.messageService.add({ severity: 'success', summary: 'Sucesso', detail: 'Produto atualizado com sucesso' });
      this.refreshProducts();
      this.editProductDialogVisible = false;
    },
    error: (error) => {
      console.error('Erro ao atualizar produto', error);
      this.messageService.add({ severity: 'error', summary: 'Erro', detail: 'Erro ao atualizar produto' });
    },
  });
}

// Gere upload de imagem no formulário de edição
onEditFileSelected(event: any) {
  const file = event.target.files[0];
  if (file) {
    const reader = new FileReader();
    reader.onload = () => {
      this.editPreviewImage = reader.result as string;
      this.editProductForm.patchValue({ fotografia: this.editPreviewImage.split(',')[1] });
    };
    reader.readAsDataURL(file);
  }
}

  openCabazProdutosDialog(cabaz: CabazModel) {
    this.cabazProdutos = cabaz.produtos;
    this.cabazProdutosDialogVisible = true;
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }
}
