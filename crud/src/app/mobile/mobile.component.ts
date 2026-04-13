import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MobileService } from '../services/mobile.service';
import { Mobile } from '../models/mobile.model';

@Component({
  selector: 'app-mobile',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './mobile.component.html',
  styleUrls: ['./mobile.component.css']
})
export class MobileComponent implements OnInit {
  mobiles: Mobile[] = [];
  mobileForm: FormGroup;
  isEditing = false;
  editingId: number | null = null;
  loading = false;
  errorMessage = '';

  constructor(private mobileService: MobileService, private fb: FormBuilder) {
    this.mobileForm = this.fb.group({
      brand: ['', Validators.required],
      model: ['', Validators.required],
      price: [0, [Validators.required, Validators.min(0)]]
    });
  }

  ngOnInit(): void {
    this.loadMobiles();
  }

  loadMobiles(): void {
    this.loading = true;
    this.mobileService.getAllMobiles().subscribe({
      next: (data) => {
        this.mobiles = data;
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = err.message;
        this.loading = false;
      }
    });
  }

  onSubmit(): void {
    if (this.mobileForm.valid) {
      const mobile: Mobile = { ...this.mobileForm.value, id: this.editingId || 0 };
      const operation = this.isEditing ? this.mobileService.updateMobile(mobile) : this.mobileService.addMobile(mobile);

      operation.subscribe({
        next: () => {
          this.loadMobiles();
          this.resetForm();
        },
        error: (err) => this.errorMessage = err.message
      });
    }
  }

  editMobile(mobile: Mobile): void {
    this.isEditing = true;
    this.editingId = mobile.id;
    this.mobileForm.patchValue(mobile);
  }

  deleteMobile(id: number): void {
    if (confirm('Are you sure you want to delete this mobile?')) {
      this.mobileService.deleteMobile(id).subscribe({
        next: () => this.loadMobiles(),
        error: (err) => this.errorMessage = err.message
      });
    }
  }

  resetForm(): void {
    this.mobileForm.reset();
    this.isEditing = false;
    this.editingId = null;
  }
}