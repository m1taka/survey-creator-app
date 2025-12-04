<template>
  <div class="survey-form">
    <div class="header">
      <h1>{{ isEditMode ? 'Edit Survey' : 'Create New Survey' }}</h1>
      <button @click="goBack" class="btn-secondary">Back</button>
    </div>

    <form @submit.prevent="handleSubmit" class="form">
      <div class="form-group">
        <label for="title">Survey Title *</label>
        <input
          id="title"
          v-model="formData.title"
          type="text"
          placeholder="Enter survey title"
          required
          class="form-input"
        />
      </div>

      <div class="form-group">
        <label for="description">Description</label>
        <textarea
          id="description"
          v-model="formData.description"
          placeholder="Enter survey description"
          rows="4"
          class="form-input"
        ></textarea>
      </div>

      <div class="questions-section">
        <div class="section-header">
          <h2>Questions</h2>
          <button type="button" @click="addQuestion" class="btn-secondary">
            Add Question
          </button>
        </div>

        <div v-if="formData.questions.length === 0" class="empty-questions">
          No questions yet. Add your first question!
        </div>

        <div 
          v-for="(question, index) in formData.questions" 
          :key="question.id"
          class="question-card"
        >
          <div class="question-header">
            <span class="question-number">Question {{ index + 1 }}</span>
            <button type="button" @click="removeQuestion(index)" class="btn-remove">
              Remove
            </button>
          </div>

          <div class="form-group">
            <label>Question Text *</label>
            <input
              v-model="question.text"
              type="text"
              placeholder="Enter your question"
              required
              class="form-input"
            />
          </div>

          <div class="form-row">
            <div class="form-group">
              <label>Question Type *</label>
              <select v-model="question.type" class="form-input">
                <option value="text">Text</option>
                <option value="multiple_choice">Multiple Choice</option>
                <option value="checkbox">Checkbox</option>
                <option value="rating">Rating</option>
                <option value="date">Date</option>
              </select>
            </div>

            <div class="form-group">
              <label class="checkbox-label">
                <input type="checkbox" v-model="question.required" />
                Required
              </label>
            </div>
          </div>

          <div v-if="['multiple_choice', 'checkbox'].includes(question.type)" class="options-section">
            <label>Options</label>
            <div v-for="(option, optIndex) in question.options" :key="option.id" class="option-row">
              <input
                v-model="option.text"
                type="text"
                placeholder="Option text"
                class="form-input"
              />
              <button type="button" @click="removeOption(index, optIndex)" class="btn-remove-small">
                ×
              </button>
            </div>
            <button type="button" @click="addOption(index)" class="btn-small">
              Add Option
            </button>
          </div>
        </div>
      </div>

      <div class="form-actions">
        <button type="submit" :disabled="isSubmitting" class="btn-primary">
          {{ isSubmitting ? 'Saving...' : (isEditMode ? 'Update Survey' : 'Create Survey') }}
        </button>
        <button type="button" @click="goBack" class="btn-secondary">
          Cancel
        </button>
      </div>
    </form>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useCreateSurvey, useUpdateSurvey, useSurvey } from '@application/hooks/useSurveyQueries'
import { QuestionType } from '@domain/survey/entities/Survey'
import type { CreateQuestionData } from '@domain/survey/entities/Survey'

const router = useRouter()
const route = useRoute()
const createSurvey = useCreateSurvey()
const updateSurvey = useUpdateSurvey()

const isEditMode = ref(false)
const surveyId = ref<string | null>(null)
const isSubmitting = ref(false)

const formData = ref({
  title: '',
  description: '',
  questions: [] as Array<CreateQuestionData & { id: string; options: Array<{ id: string; text: string; value: string }> }>
})

onMounted(async () => {
  const id = route.params.id as string
  if (id) {
    isEditMode.value = true
    surveyId.value = id
    const { data: survey } = useSurvey(id)
    if (survey.value) {
      formData.value = {
        title: survey.value.title,
        description: survey.value.description,
        questions: survey.value.questions.map(q => ({
          id: q.id,
          text: q.text,
          type: q.type,
          options: q.options,
          required: q.required,
          order: q.order
        }))
      }
    }
  }
})

const addQuestion = () => {
  formData.value.questions.push({
    id: crypto.randomUUID(),
    text: '',
    type: QuestionType.TEXT,
    options: [],
    required: false,
    order: formData.value.questions.length
  })
}

const removeQuestion = (index: number) => {
  formData.value.questions.splice(index, 1)
  // Update order
  formData.value.questions.forEach((q, i) => {
    q.order = i
  })
}

const addOption = (questionIndex: number) => {
  const question = formData.value.questions[questionIndex]
  question.options.push({
    id: crypto.randomUUID(),
    text: '',
    value: `option_${question.options.length + 1}`
  })
}

const removeOption = (questionIndex: number, optionIndex: number) => {
  formData.value.questions[questionIndex].options.splice(optionIndex, 1)
}

const handleSubmit = async () => {
  isSubmitting.value = true
  try {
    // Transform questions to match API format (without the Vue-specific id field at top level)
    const questionsPayload = formData.value.questions.map(q => ({
      text: q.text,
      type: q.type,
      options: q.options,
      required: q.required,
      order: q.order
    }))

    const payload = {
      title: formData.value.title,
      description: formData.value.description,
      questions: questionsPayload
    }

    if (isEditMode.value && surveyId.value) {
      await updateSurvey.mutateAsync({
        id: surveyId.value,
        survey: payload
      })
    } else {
      await createSurvey.mutateAsync(payload)
    }
    router.push('/surveys')
  } catch (error) {
    console.error('Error saving survey:', error)
    alert('Error saving survey. Please try again.')
  } finally {
    isSubmitting.value = false
  }
}

const goBack = () => {
  router.push('/surveys')
}
</script>

<style scoped>
.survey-form {
  padding: 2rem;
  max-width: 800px;
  margin: 0 auto;
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 2rem;
}

h1 {
  font-size: 2rem;
  color: #333;
}

h2 {
  font-size: 1.5rem;
  color: #333;
}

.form {
  background: white;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 2rem;
}

.form-group {
  margin-bottom: 1.5rem;
}

.form-row {
  display: grid;
  grid-template-columns: 1fr auto;
  gap: 1rem;
  align-items: end;
}

label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: 500;
  color: #333;
}

.checkbox-label {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  margin-bottom: 0;
}

.form-input {
  width: 100%;
  padding: 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 1rem;
  transition: border-color 0.2s;
}

.form-input:focus {
  outline: none;
  border-color: #3b82f6;
}

textarea.form-input {
  resize: vertical;
}

.questions-section {
  margin-top: 2rem;
  padding-top: 2rem;
  border-top: 2px solid #e5e7eb;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.5rem;
}

.empty-questions {
  text-align: center;
  padding: 2rem;
  color: #666;
  background: #f9fafb;
  border-radius: 8px;
}

.question-card {
  background: #f9fafb;
  border: 1px solid #e5e7eb;
  border-radius: 8px;
  padding: 1.5rem;
  margin-bottom: 1rem;
}

.question-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
}

.question-number {
  font-weight: 600;
  color: #3b82f6;
}

.options-section {
  margin-top: 1rem;
  padding-top: 1rem;
  border-top: 1px solid #e5e7eb;
}

.option-row {
  display: flex;
  gap: 0.5rem;
  margin-bottom: 0.5rem;
}

.btn-primary, .btn-secondary, .btn-small, .btn-remove, .btn-remove-small {
  padding: 0.5rem 1rem;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 500;
  transition: all 0.2s;
}

.btn-primary {
  background: #3b82f6;
  color: white;
}

.btn-primary:hover:not(:disabled) {
  background: #2563eb;
}

.btn-primary:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.btn-secondary {
  background: #e5e7eb;
  color: #374151;
}

.btn-secondary:hover {
  background: #d1d5db;
}

.btn-small {
  padding: 0.375rem 0.75rem;
  font-size: 0.875rem;
  background: #3b82f6;
  color: white;
}

.btn-small:hover {
  background: #2563eb;
}

.btn-remove {
  padding: 0.375rem 0.75rem;
  font-size: 0.875rem;
  background: #ef4444;
  color: white;
}

.btn-remove:hover {
  background: #dc2626;
}

.btn-remove-small {
  padding: 0.25rem 0.5rem;
  background: #ef4444;
  color: white;
  font-size: 1.25rem;
  line-height: 1;
}

.btn-remove-small:hover {
  background: #dc2626;
}

.form-actions {
  display: flex;
  gap: 1rem;
  margin-top: 2rem;
  padding-top: 2rem;
  border-top: 2px solid #e5e7eb;
}
</style>
