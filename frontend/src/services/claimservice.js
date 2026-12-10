
import axios from 'axios'

const api = axios.create({
  baseURL: '/api',
})

export const getAllClaims = async () => {
  const response = await api.get('/Claims')
  return response.data
}

export const getDashboardSummary = async () => {
  const response = await api.get('/dashboard/summary')
  return response.data
}

export const getClaimById = async (id) => {
  const response = await api.get(`/Claims/${id}`)
  return response.data
}

export const createClaim = async (claimData) => {
  const response = await api.post('/Claims', claimData)
  return response.data
}

export const updateClaimStatus = async (id, statusData) => {
  const response = await api.put(`/Claims/${id}/status`, statusData)
  return response.data
}

export const uploadClaimDocument = async (claimId, adjusterId, file) => {
  const formData = new FormData()
  formData.append('file', file)

  const response = await api.post(
    `/Documents/upload?claimId=${claimId}&adjusterId=${adjusterId}`,
    formData
  )
  return response.data
}

export const getClaimDocuments = async (claimId) => {
  const response = await api.get(`/Documents/claim/${claimId}`)
  return response.data
}

export const sendClaimCommunication = async (communication) => {
  const response = await api.post('/Communications', communication)
  return response.data
}

export const getClaimCommunications = async (claimId) => {
  const response = await api.get(`/Communications/claim/${claimId}`)
  return response.data
}

export const getRepairers = async () => {
  const response = await api.get('/Repairers')
  return response.data
}

export const assignRepairer = async (claimId, repairerId) => {
  const response = await api.post(
    `/Repairers/assign?claimId=${claimId}&repairerId=${repairerId}`
  )
  return response.data
}