<template>
  <div class="survey-list">
    <div class="header">
      <h1>Surveys</h1>
      <button @click="navigateToCreate" class="btn-primary">Create New Survey</button>
    </div>

    <div v-if="isLoading" class="loading">Loading surveys...</div>
    <div v-else-if="error" class="error">Error loading surveys: {{ error }}</div>
    <div v-else-if="surveys && surveys.length === 0" class="empty">
      No surveys found. Create your first survey!
    </div>
    
    <div v-else class="survey-grid">
      <div 
        v-for="survey in surveys" 
        :key="survey.id" 
        class="survey-card"
        @click="navigateToDetail(survey.id)"
      >
        <div class="survey-header">
          <h3>{{ survey.title }}</h3>
          <span :class="['status-badge', survey.status]">{{ survey.status }}</span>
        </div>
        <p class="survey-description">{{ survey.description }}</p>
        <div class="survey-meta">
          <span>{{ survey.questions.length }} questions</span>
          <span>Created: {{ formatDate(survey.createdAt) }}</span>
        </div>
        <div class="survey-actions" @click.stop>
          <button @click="handlePublish(survey.id)" v-if="survey.status === 'draft'" class="btn-small">
            Publish
          </button>
          <button @click="handleArchive(survey.id)" v-if="survey.status === 'published'" class="btn-small">
            Archive
          </button>
          <button @click="handleEdit(survey.id)" class="btn-small">Edit</button>
          <button @click="handleDelete(survey.id)" class="btn-small btn-danger">Delete</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'
import { useSurveys, useDeleteSurvey, usePublishSurvey, useArchiveSurvey } from '@application/hooks/useSurveyQueries'

const router = useRouter()
const { data: surveys, isLoading, error } = useSurveys()
const deleteSurvey = useDeleteSurvey()
const publishSurvey = usePublishSurvey()
const archiveSurvey = useArchiveSurvey()

const navigateToCreate = () => {
  router.push('/surveys/create')
}

const navigateToDetail = (id: string) => {
  router.push(`/surveys/${id}`)
}

const handleEdit = (id: string) => {
  router.push(`/surveys/${id}/edit`)
}

const handleDelete = async (id: string) => {
  if (confirm('Are you sure you want to delete this survey?')) {
    await deleteSurvey.mutateAsync(id)
  }
}

const handlePublish = async (id: string) => {
  if (confirm('Are you sure you want to publish this survey?')) {
    await publishSurvey.mutateAsync(id)
  }
}

const handleArchive = async (id: string) => {
  if (confirm('Are you sure you want to archive this survey?')) {
    await archiveSurvey.mutateAsync(id)
  }
}

const formatDate = (date: Date) => {
  return new Date(date).toLocaleDateString()
}
</script>

<style scoped>
.survey-list {
  padding: 2rem;
  max-width: 1200px;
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

.survey-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(350px, 1fr));
  gap: 1.5rem;
}

.survey-card {
  background: white;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 1.5rem;
  cursor: pointer;
  transition: all 0.3s ease;
}

.survey-card:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  transform: translateY(-2px);
}

.survey-header {
  display: flex;
  justify-content: space-between;
  align-items: start;
  margin-bottom: 1rem;
}

.survey-header h3 {
  font-size: 1.25rem;
  color: #333;
  margin: 0;
  flex: 1;
}

.status-badge {
  padding: 0.25rem 0.75rem;
  border-radius: 12px;
  font-size: 0.75rem;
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

.survey-description {
  color: #666;
  margin-bottom: 1rem;
  line-height: 1.5;
}

.survey-meta {
  display: flex;
  justify-content: space-between;
  font-size: 0.875rem;
  color: #888;
  margin-bottom: 1rem;
}

.survey-actions {
  display: flex;
  gap: 0.5rem;
  flex-wrap: wrap;
}

.btn-primary, .btn-small {
  padding: 0.5rem 1rem;
  border: none;
  border-radius: 6px;
  background: #3b82f6;
  color: white;
  cursor: pointer;
  font-weight: 500;
  transition: background 0.2s;
}

.btn-primary:hover, .btn-small:hover {
  background: #2563eb;
}

.btn-small {
  padding: 0.375rem 0.75rem;
  font-size: 0.875rem;
}

.btn-danger {
  background: #ef4444;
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
