<template>
  <div>

    <!-- Header row -->
    <div class="flex items-center justify-between mb-6">
      <p class="text-sm text-gray-500">{{ categories.length }} categories found</p>
      <button
        @click="openAdd"
        class="bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-medium px-4 py-2 rounded-lg"
      >
        + Add Category
      </button>
    </div>

    <p v-if="apiError" class="text-red-500 text-sm mb-4">{{ apiError }}</p>

    <!-- Table -->
    <div class="bg-white rounded-xl shadow-sm overflow-hidden">
      <table class="w-full text-sm">
        <thead class="bg-gray-50 text-gray-500 uppercase text-xs tracking-wider">
          <tr>
            <th class="px-6 py-3 text-left">#</th>
            <th class="px-6 py-3 text-left">Name</th>
            <th class="px-6 py-3 text-right">Actions</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-gray-100">
          <tr v-if="categories.length === 0">
            <td colspan="3" class="px-6 py-8 text-center text-gray-400">
              No categories yet. Add one!
            </td>
          </tr>
          <tr
            v-for="(cat, index) in categories"
            :key="cat.id"
            class="hover:bg-gray-50 transition-colors"
          >
            <td class="px-6 py-3 text-gray-400">{{ index + 1 }}</td>
            <td class="px-6 py-3 font-medium text-gray-800">{{ cat.name }}</td>
            <td class="px-6 py-3 text-right space-x-2">
              <button
                @click="openEdit(cat)"
                class="text-indigo-600 hover:underline text-xs font-medium"
              >Edit</button>
              <button
                @click="openDelete(cat)"
                class="text-red-500 hover:underline text-xs font-medium"
              >Delete</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Add / Edit Modal -->
    <AppModal v-model="showFormModal" :title="isEditing ? 'Edit Category' : 'Add Category'">
      <div class="space-y-4">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">Name</label>
          <input
            v-model="form.name"
            type="text"
            placeholder="e.g. Electronics"
            class="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
          <p v-if="formError" class="text-red-500 text-xs mt-1">{{ formError }}</p>
        </div>
        <div class="flex justify-end gap-2 pt-2">
          <button
            @click="showFormModal = false"
            class="px-4 py-2 text-sm rounded-lg border border-gray-300 text-gray-600 hover:bg-gray-50"
          >Cancel</button>
          <button
            @click="saveCategory"
            class="px-4 py-2 text-sm rounded-lg bg-indigo-600 text-white hover:bg-indigo-700"
          >{{ isEditing ? 'Update' : 'Save' }}</button>
        </div>
      </div>
    </AppModal>

    <!-- Delete Confirm Modal -->
    <AppModal v-model="showDeleteModal" title="Delete Category">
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
            @click="deleteCategory"
            class="px-4 py-2 text-sm rounded-lg bg-red-500 text-white hover:bg-red-600"
          >Delete</button>
        </div>
      </div>
    </AppModal>

  </div>
</template>

<script setup>
import { ref, watch, onMounted } from 'vue'
import AppModal from '../components/AppModal.vue'
import { categoryApi } from '../api/index'

const categories      = ref([])
const loading         = ref(false)
const apiError        = ref('')

const showFormModal   = ref(false)
const showDeleteModal = ref(false)
const isEditing       = ref(false)
const selected        = ref(null)
const form            = ref({ name: '' })
const formError       = ref('')

watch(() => form.value.name, (name) => {
  if (name.length > 15) {
    formError.value = 'Name must be 15 characters or fewer.'
  } else {
    formError.value = ''
  }
})

const fetchCategories = async () => {
  loading.value = true
  apiError.value = ''
  try {
    categories.value = await categoryApi.getAll()
  } catch (e) {
    apiError.value = e.message
  } finally {
    loading.value = false
  }
}

onMounted(fetchCategories)

const openAdd = () => {
  isEditing.value = false
  form.value = { name: '' }
  formError.value     = ''
  showFormModal.value = true
}

const openEdit = (cat) => {
  isEditing.value     = true
  selected.value      = cat
  form.value          = { name: cat.name }
  formError.value     = ''
  showFormModal.value = true
}

const openDelete = (cat) => {
  selected.value        = cat
  showDeleteModal.value = true
}

const saveCategory = async () => {
  if (!form.value.name.trim()) {
    formError.value = 'Name is required.'
    return
  }
  if (form.value.name.length > 15) return
  try {
    if (isEditing.value) {
      await categoryApi.update(selected.value.id, form.value.name.trim())
    } else {
      await categoryApi.create(form.value.name.trim())
    }
    showFormModal.value = false
    await fetchCategories()
  } catch (e) {
    formError.value = e.message
  }
}

const deleteCategory = async () => {
  try {
    await categoryApi.remove(selected.value.id)
    showDeleteModal.value = false
    await fetchCategories()
  } catch (e) {
    apiError.value = e.message
  }
}
</script>