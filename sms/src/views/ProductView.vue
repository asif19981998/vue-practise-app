<template>
  <div>

    <p v-if="apiError" class="text-red-500 text-sm mb-4">{{ apiError }}</p>

   
    <div class="flex items-center justify-between mb-6">
      <p class="text-sm text-gray-500">{{ products.length }} products found</p>
      <button
        @click="openAdd"
        class="bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-medium px-4 py-2 rounded-lg"
      >
        + Add Product
      </button>
    </div>

    
    <div class="bg-white rounded-xl shadow-sm overflow-hidden">
      <table class="w-full text-sm">
        <thead class="bg-gray-50 text-gray-500 uppercase text-xs tracking-wider">
          <tr>
            <th class="px-6 py-3 text-left">#</th>
            <th class="px-6 py-3 text-left">Name</th>
            <th class="px-6 py-3 text-left">Category</th>
            <th class="px-6 py-3 text-left">Price</th>
            <th class="px-6 py-3 text-left">Stock</th>
            <th class="px-6 py-3 text-right">Actions</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-gray-100">
          <tr v-if="products.length === 0">
            <td colspan="6" class="px-6 py-8 text-center text-gray-400">
              No products yet. Add one!
            </td>
          </tr>
          <tr
            v-for="(product, index) in products"
            :key="product.id"
            class="hover:bg-gray-50 transition-colors"
          >
            <td class="px-6 py-3 text-gray-400">{{ index + 1 }}</td>
            <td class="px-6 py-3 font-medium text-gray-800">{{ product.name }}</td>
            <td class="px-6 py-3 text-gray-600">{{ product.categoryName }}</td>
            <td class="px-6 py-3 text-gray-600">{{ product.price }}</td>
            <td class="px-6 py-3">
              <span
                class="px-2 py-0.5 rounded-full text-xs font-semibold"
                :class="product.quantity <= 5
                  ? 'bg-red-100 text-red-600'
                  : 'bg-green-100 text-green-700'"
              >
                {{ product.quantity }}
              </span>
            </td>
            <td class="px-6 py-3 text-right space-x-2">
              <button
                @click="openEdit(product)"
                class="text-indigo-600 hover:underline text-xs font-medium"
              >Edit</button>
              <button
                @click="openDelete(product)"
                class="text-red-500 hover:underline text-xs font-medium"
              >Delete</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <AppModal v-model="showFormModal" :title="isEditing ? 'Edit Product' : 'Add Product'">
      <div class="space-y-4">

       
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Product Name</label>
          <input
            v-model="form.name"
            type="text"
            placeholder="e.g. USB Cable"
            class="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
          <p v-if="errors.name" class="text-red-500 text-xs mt-1">{{ errors.name }}</p>
        </div>

       
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Category</label>
          <select
            v-model="form.categoryId"
            class="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
          >
            <option value="" disabled>Select a category</option>
            <option v-for="cat in categories" :key="cat.id" :value="cat.id">
              {{ cat.name }}
            </option>
          </select>
          <p v-if="errors.categoryId" class="text-red-500 text-xs mt-1">{{ errors.categoryId }}</p>
        </div>

      
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Price</label>
          <input
            v-model.number="form.price"
            type="number"
            min="0"
            step="0.01"
            placeholder="0.00"
            class="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
          <p v-if="errors.price" class="text-red-500 text-xs mt-1">{{ errors.price }}</p>
        </div>

      
        <div v-if="!isEditing">
          <label class="block text-sm font-medium text-gray-700 mb-1">Opening Stock</label>
          <input
            v-model.number="form.quantity"
            type="number"
            min="0"
            placeholder="0"
            class="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
          <p v-if="errors.quantity" class="text-red-500 text-xs mt-1">{{ errors.quantity }}</p>
        </div>

     
        <div class="flex justify-end gap-2 pt-2">
          <button
            @click="showFormModal = false"
            class="px-4 py-2 text-sm rounded-lg border border-gray-300 text-gray-600 hover:bg-gray-50"
          >Cancel</button>
          <button
            @click="saveProduct"
            class="px-4 py-2 text-sm rounded-lg bg-indigo-600 text-white hover:bg-indigo-700"
          >{{ isEditing ? 'Update' : 'Save' }}</button>
        </div>

      </div>
    </AppModal>

   
    <AppModal v-model="showDeleteModal" title="Delete Product">
      <div class="space-y-4">
        <p class="text-sm text-gray-600">
          Are you sure you want to delete
          <span class="font-semibold text-gray-800">{{ selected?.name }}</span>?
        </p>
        <div class="flex justify-end gap-2 pt-2">
          <button
            @click="showDeleteModal = false"
            class="px-4 py-2 text-sm rounded-lg border border-gray-300 text-gray-600 hover:bg-gray-50"
          >Cancel</button>
          <button
            @click="deleteProduct"
            class="px-4 py-2 text-sm rounded-lg bg-red-500 text-white hover:bg-red-600"
          >Delete</button>
        </div>
      </div>
    </AppModal>

  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import AppModal from '../components/AppModal.vue'
import { categoryApi, productApi } from '../api/index'

const categories = ref([])
const products   = ref([])
const apiError   = ref('')

const fetchAll = async () => {
  apiError.value = ''
  try {
    ;[categories.value, products.value] = await Promise.all([
      categoryApi.getAll(),
      productApi.getAll(),
    ])
  } catch (e) {
    apiError.value = e.message
  }
}

onMounted(fetchAll)

// ── Modal state ────────────────────────────────────────────────
const showFormModal   = ref(false)
const showDeleteModal = ref(false)
const isEditing       = ref(false)
const selected        = ref(null)

// ── Form & errors ──────────────────────────────────────────────
const emptyForm = () => ({ name: '', categoryId: '', price: 0, quantity: 0 })
const form   = ref(emptyForm())
const errors = ref({})

const validate = () => {
  const e = {}
  if (!form.value.name.trim()) e.name       = 'Name is required.'
  if (!form.value.categoryId)  e.categoryId = 'Category is required.'
  if (form.value.price < 0)    e.price      = 'Price cannot be negative.'
  if (!isEditing.value && form.value.quantity < 0)
                               e.quantity   = 'Quantity cannot be negative.'
  errors.value = e
  return Object.keys(e).length === 0
}

// ── Open helpers ───────────────────────────────────────────────
const openAdd = async () => {
  isEditing.value     = false
  form.value          = emptyForm()
  errors.value        = {}
  if (categories.value.length === 0) {
    categories.value = await categoryApi.getAll()
  }
  showFormModal.value = true
}

const openEdit = async (product) => {
  isEditing.value     = true
  selected.value      = product
  form.value          = { name: product.name, categoryId: product.categoryId, price: product.price, quantity: product.quantity }
  errors.value        = {}
  if (categories.value.length === 0) {
    categories.value = await categoryApi.getAll()
  }
  showFormModal.value = true
}

const openDelete = (product) => {
  selected.value        = product
  showDeleteModal.value = true
}

// ── Actions ────────────────────────────────────────────────────
const saveProduct = async () => {
  if (!validate()) return
  try {
    if (isEditing.value) {
      await productApi.update(selected.value.id, {
        name:       form.value.name.trim(),
        categoryId: form.value.categoryId,
        price:      form.value.price,
      })
    } else {
      await productApi.create({
        name:       form.value.name.trim(),
        categoryId: form.value.categoryId,
        price:      form.value.price,
        quantity:   form.value.quantity,
      })
    }
    showFormModal.value = false
    await fetchAll()
  } catch (e) {
    errors.value.name = e.message
  }
}

const deleteProduct = async () => {
  try {
    await productApi.remove(selected.value.id)
    showDeleteModal.value = false
    await fetchAll()
  } catch (e) {
    apiError.value = e.message
  }
}
</script>