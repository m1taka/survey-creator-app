<template>
  <div class="survey-detail">
    <div v-if="isLoading" class="loading">Loading survey...</div>
    <div v-else-if="error" class="error">Error loading survey</div>
    <div v-else-if="survey" class="survey-content">
      <div class="header">
        <div>
          <h1>{{ survey.title }}</h1>
          <span :class="['status-badge', survey.status]">{{ survey.status }}</span>
        </div>
        <div class="header-actions">
          <button @click="handleEdit" class="btn-secondary">Edit</button>
          <button @click="goBack" class="btn-secondary">Back</button>
        </div>
      </div>

      <div class="survey-info">
        <p class="description">{{ survey.description }}</p>
        <div class="meta">
          <span>Created: {{ formatDate(survey.createdAt) }}</span>
          <span>Updated: {{ formatDate(survey.updatedAt) }}</span>
          <span>Questions: {{ survey.questions.length }}</span>
        </div>
      </div>

      <div class="questions-section">
        <h2>Questions</h2>
        <div v-if="survey.questions.length === 0" class="empty">
          No questions in this survey.
        </div>
        <div v-else class="questions-list">
          <div 
            v-for="(question, index) in survey.questions" 
            :key="question.id"
            class="question-item"
          >
            <div class="question-header">
              <span class="question-number">{{ index + 1 }}</span>
              <span class="question-type">{{ formatQuestionType(question.type) }}</span>
              <span v-if="question.required" class="required-badge">Required</span>
            </div>
            <p class="question-text">{{ question.text }}</p>
            <div v-if="question.options.length > 0" class="question-options">
              <div v-for="option in question.options" :key="option.id" class="option">
                • {{ option.text }}
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="actions">
        <button 
          v-if="survey.status === 'draft'" 
          @click="handlePublish" 
          class="btn-primary"
        >
          Publish Survey
        </button>
        <button 
          v-if="survey.status === 'published'" 
          @click="handleArchive" 
          class="btn-secondary"
        >
          Archive Survey
        </button>
        <button @click="handleDelete" class="btn-danger">
          Delete Survey
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useSurvey, useDeleteSurvey, usePublishSurvey, useArchiveSurvey } from '@application/hooks/useSurveyQueries'

const router = useRouter()
const route = useRoute()
const surveyId = computed(() => route.params.id as string)

const { data: survey, isLoading, error } = useSurvey(surveyId.value)
const deleteSurvey = useDeleteSurvey()
const publishSurvey = usePublishSurvey()
const archiveSurvey = useArchiveSurvey()

const goBack = () => {
  router.push('/surveys')
}

const handleEdit = () => {
  router.push(`/surveys/${surveyId.value}/edit`)
}

const handleDelete = async () => {
  if (confirm('Are you sure you want to delete this survey?')) {
    await deleteSurvey.mutateAsync(surveyId.value)
    router.push('/surveys')
  }
}

const handlePublish = async () => {
  if (confirm('Are you sure you want to publish this survey?')) {
    await publishSurvey.mutateAsync(surveyId.value)
  }
}

const handleArchive = async () => {
  if (confirm('Are you sure you want to archive this survey?')) {
    await archiveSurvey.mutateAsync(surveyId.value)
  }
}

const formatDate = (date: Date) => {
  return new Date(date).toLocaleDateString()
}

const formatQuestionType = (type: string) => {
  return type.split('_').map(word => 
    word.charAt(0).toUpperCase() + word.slice(1)
  ).join(' ')
}
</script>

<style scoped>
.survey-detail {
  padding: 2rem;
  max-width: 900px;
  margin: 0 auto;
}

.survey-content {
  background: white;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 2rem;
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: start;
  margin-bottom: 2rem;
  padding-bottom: 1.5rem;
  border-bottom: 2px solid #e5e7eb;
}

.header > div:first-child {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.header-actions {
  display: flex;
  gap: 0.5rem;
}

h1 {
  font-size: 2rem;
  color: #333;
  margin: 0;
}

h2 {
  font-size: 1.5rem;
  color: #333;
  margin-bottom: 1rem;
}

.status-badge {
  padding: 0.375rem 0.875rem;
  border-radius: 12px;
  font-size: 0.875rem;
  font-weight: 600;
  text-transform: uppercase;
}

.status-badge.draft {
  background: #fef3c7;
  color: #92400e;
}

.status-badge.published {
  background: #d1fae5;
  color: #065f46;
}

.status-badge.archived {
  background: #e5e7eb;
  color: #374151;
}

.survey-info {
  margin-bottom: 2rem;
}

.description {
  font-size: 1.125rem;
  color: #666;
  line-height: 1.6;
  margin-bottom: 1rem;
}

.meta {
  display: flex;
  gap: 2rem;
  font-size: 0.875rem;
  color: #888;
}

.questions-section {
  margin-bottom: 2rem;
  padding-top: 2rem;
  border-top: 2px solid #e5e7eb;
}

.questions-list {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.question-item {
  background: #f9fafb;
  border: 1px solid #e5e7eb;
  border-radius: 8px;
  padding: 1.5rem;
}

.question-header {
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 0.75rem;
}

.question-number {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 28px;
  height: 28px;
  background: #3b82f6;
  color: white;
  border-radius: 50%;
  font-weight: 600;
  font-size: 0.875rem;
}

.question-type {
  padding: 0.25rem 0.75rem;
  background: #e5e7eb;
  color: #374151;
  border-radius: 12px;
  font-size: 0.75rem;
  font-weight: 600;
}

.required-badge {
  padding: 0.25rem 0.75rem;
  background: #fee2e2;
  color: #991b1b;
  border-radius: 12px;
  font-size: 0.75rem;
  font-weight: 600;
}

.question-text {
  font-size: 1.125rem;
  color: #333;
  margin: 0 0 0.75rem 0;
}

.question-options {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  margin-top: 0.75rem;
  padding-left: 1rem;
}

.option {
  color: #666;
}

.actions {
  display: flex;
  gap: 1rem;
  padding-top: 2rem;
  border-top: 2px solid #e5e7eb;
}

.btn-primary, .btn-secondary, .btn-danger {
  padding: 0.75rem 1.5rem;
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

.btn-primary:hover {
  background: #2563eb;
}

.btn-secondary {
  background: #e5e7eb;
  color: #374151;
}

.btn-secondary:hover {
  background: #d1d5db;
}

.btn-danger {
  background: #ef4444;
  color: white;
}

.btn-danger:hover {
  background: #dc2626;
}

.loading, .error, .empty {
  text-align: center;
  padding: 3rem;
  color: #666;
}

.error {
  color: #ef4444;
}
</style>
