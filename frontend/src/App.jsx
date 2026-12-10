
import { useEffect, useState } from 'react'
import {
  getAllClaims,
  getDashboardSummary,
  getClaimById,
  uploadClaimDocument,
  getClaimDocuments,
  sendClaimCommunication,
  getClaimCommunications,
  getRepairers,
assignRepairer,
} from './services/claimservice'
import './App.css'


function App() {
  const [claims, setClaims] = useState([])
  const [selectedClaim, setSelectedClaim] = useState(null)
  const [selectedFile, setSelectedFile] = useState(null)
  const [documents, setDocuments] = useState([])
  const [communications, setCommunications] = useState([])
  const [repairers, setRepairers] = useState([])
const [selectedRepairerId, setSelectedRepairerId] = useState('')
const [recipientName, setRecipientName] = useState('')
const [message, setMessage] = useState('')
const [summary, setSummary] = useState(null)
const [loading, setLoading] = useState(true)
const [error, setError] = useState('')

useEffect(() => {
  const loadDashboard = async () => {
    try {
      setLoading(true)

      const [claimsData, summaryData] = await Promise.all([
        getAllClaims(),
        getDashboardSummary(),
      ])

      setClaims(claimsData)
      setSummary(summaryData)
    } catch (error) {
      console.error('Dashboard loading failed:', error)
      setError('Unable to load dashboard data.')
    } finally {
      setLoading(false)
    }
  }

  loadDashboard()
}, [])

const handleViewClaim = async (claimId) => {
  try {
    const data = await getClaimById(claimId)
    setSelectedClaim(data)

    const uploadedDocuments = await getClaimDocuments(claimId)
    setDocuments(uploadedDocuments)
    const claimCommunications = await getClaimCommunications(claimId)
    setCommunications(claimCommunications)
    const availableRepairers = await getRepairers()
    setRepairers(availableRepairers)
  } catch (error) {
    console.error('Failed to load claim details:', error)
    alert('Unable to load claim details.')
  }
}

const handleDocumentUpload = async () => {
  if (!selectedFile) {
    alert('Please select a document.')
    return
  }

  try {
    await uploadClaimDocument(
      selectedClaim.claimId,
      3,
      //selectedClaim.adjusterId,
      selectedFile
    )

    alert('Document uploaded successfully.')
    const uploadedDocuments = await getClaimDocuments(selectedClaim.claimId)
    setDocuments(uploadedDocuments)
    setSelectedFile(null)
  } catch (error) {
  console.error('Document upload failed:', error.response?.data || error)
  alert(
    error.response?.data?.title ||
    error.response?.data ||
    error.message ||
    'Document upload failed.'
  )
}
}
const handleSendCommunication = async () => {
  if (!recipientName.trim() || !message.trim()) {
    alert('Please enter recipient name and message.')
    return
  }

  try {
    await sendClaimCommunication({
      claimId: selectedClaim.claimId,
      adjusterId: 3,
      recipientType: 'Repairer',
      recipientName,
      message,
    })

    const updatedCommunications =
      await getClaimCommunications(selectedClaim.claimId)

    setCommunications(updatedCommunications)
    setRecipientName('')
    setMessage('')

    alert('Communication saved successfully.')
  } catch (error) {
    console.error('Communication failed:', error.response?.data || error)
    alert('Unable to save communication.')
  }
}
const handleAssignRepairer = async () => {
  if (!selectedRepairerId) {
    alert('Please select a repairer.')
    return
  }

  try {
    await assignRepairer(
      selectedClaim.claimId,
      Number(selectedRepairerId)
    )

    alert('Repairer assigned successfully.')
    setSelectedRepairerId('')
  } catch (error) {
    console.error('Repairer assignment failed:', error.response?.data || error)
    alert(error.response?.data || 'Unable to assign repairer.')
  }
}
  return (
    <div className="app-container">
      {/* Sidebar */}
      <aside className="sidebar">
        <div className="brand">
          <i className="bi bi-shield-check"></i>
          <span>ProtectYou</span>
        </div>

        <div className="sidebar-label">WORKSPACE</div>

        <nav>
          <a href="#" className="nav-item active">
            <i className="bi bi-grid"></i>
            Dashboard
          </a>

          <a
  href="#"
  className="nav-item"
  onClick={(e) => {
    e.preventDefault()

    const claimsSection = document.getElementById('claims-list')

    if (claimsSection) {
      claimsSection.scrollIntoView({
        behavior: 'smooth',
        block: 'start'
      })
    }
  }}
>
  <i className="bi bi-clipboard2-check"></i>
  Claims
</a>

        </nav>

        <div className="sidebar-footer">
          <i className="bi bi-person-circle"></i>
          <div>
            <strong>Claims Adjuster</strong>
            <small>Administrator</small>
          </div>
        </div>
      </aside>

      {/* Main Content */}
      <main className="main-content">
        <header className="topbar">
          <div>
            <span className="breadcrumb-text">Workspace / Dashboard</span>
            <h5>Claims Overview</h5>
          </div>

          <div className="topbar-actions">
            <button className="icon-button">
              <i className="bi bi-bell"></i>
            </button>
            <span className="user-avatar">CA</span>
          </div>
        </header>

        <div className="dashboard-content">
          {loading && <p>Loading dashboard...</p>}

{error && (
  <div className="alert alert-danger">
    {error}
  </div>
)}
          {selectedClaim && (
  <div className="claims-section mb-4">
    <div className="section-header">
      <h5>Claim Details - {selectedClaim.claimNumber}</h5>
      <button
        className="btn btn-sm btn-outline-secondary"
        onClick={() => setSelectedClaim(null)}
      >
        Close
      </button>
    </div>

    <div className="row g-3 p-3">
  {[
    ['Claimant', selectedClaim.claimantName, 'bi-person'],
    ['Claim Type', selectedClaim.claimType, 'bi-car-front'],
    ['Status', selectedClaim.status, 'bi-clipboard-check'],
    ['Policy Number', selectedClaim.policyNumber, 'bi-file-text'],
    ['Market', selectedClaim.marketName, 'bi-globe'],
    ['Adjuster', selectedClaim.adjusterName, 'bi-person-badge'],
    ['Estimated Liability', `₹${Number(selectedClaim.estimatedLiability ?? 0).toLocaleString('en-IN')}`, 'bi-calculator'],
    ['Paid Amount', `₹${Number(selectedClaim.paidAmount ?? 0).toLocaleString('en-IN')}`, 'bi-currency-rupee']
  ].map(([label, value, icon]) => (
    <div className="col-md-6 col-lg-3" key={label}>
      <div className="claim-info-card">
        <div className="claim-info-icon">
          <i className={`bi ${icon}`}></i>
        </div>
        <small>{label}</small>
        <strong>{value}</strong>
      </div>
    </div>
  ))}
</div>
    <div className="mt-4 p-3 border rounded">
  <h6>Upload Claim Document</h6>

  <input
    type="file"
    className="form-control mb-3"
    onChange={(e) => setSelectedFile(e.target.files[0])}
  />

  <button
    className="btn btn-primary"
    onClick={handleDocumentUpload}
    disabled={!selectedFile}
  >
    <i className="bi bi-upload me-2"></i>
    Upload Document
  </button>
  <div className="mt-4 p-3 border rounded">
  <h6>Uploaded Documents</h6>

  {documents.length === 0 ? (
    <p className="text-muted mb-0">No documents uploaded yet.</p>
  ) : (
    <ul className="list-group">
      {documents.map((doc) => (
        <li
          key={doc.documentId}
          className="list-group-item d-flex justify-content-between"
        >
          <span>
            <i className="bi bi-file-earmark-text me-2"></i>
            {doc.fileName}
          </span>
          <small className="text-muted">
            {(doc.fileSizeBytes / 1024).toFixed(1)} KB
          </small>
        </li>
      ))}
    </ul>
    
  )}
  <div className="mt-4">
  <h5>Claim Communications</h5>

  <div className="mb-3">
    <label className="form-label">Recipient Name</label>
    <input
      type="text"
      className="form-control"
      value={recipientName}
      onChange={(e) => setRecipientName(e.target.value)}
      placeholder="Enter recipient name"
    />
  </div>

  <div className="mb-3">
    <label className="form-label">Message</label>
    <textarea
      className="form-control"
      rows="3"
      value={message}
      onChange={(e) => setMessage(e.target.value)}
      placeholder="Enter communication message"
    />
  </div>

  <button
    className="btn btn-primary"
    onClick={handleSendCommunication}
  >
    Send Communication
  </button>

  <h6 className="mt-4">Communication History</h6>

  {communications.map((item) => (
    <div key={item.claimCommunicationId} className="border rounded p-3 mb-2">
      <strong>{item.recipientName}</strong>
      <p className="mb-1">{item.message}</p>
      <small className="text-muted">
        {new Date(item.sentAt).toLocaleString()}
      </small>
    </div>
  ))}
  <div className="mt-4">
  <h5>Assign Repairer</h5>

  <div className="mb-3">
    <label className="form-label">Select Repairer</label>

    <select
      className="form-select"
      value={selectedRepairerId}
      onChange={(e) => setSelectedRepairerId(e.target.value)}
    >
      <option value="">Choose a repairer</option>

      {repairers.map((repairer) => (
        <option
          key={repairer.repairerId}
          value={repairer.repairerId}
        >
          {repairer.name}
        </option>
      ))}
    </select>
  </div>

  <button
    className="btn btn-primary"
    onClick={handleAssignRepairer}
  >
    Assign Repairer
  </button>
</div>
</div>
</div>
</div>
  </div>
)}
          <div className="welcome-section">
            <div>
              <h4>Hello, Claims Team</h4>
              <p>Here's what's happening with your claims today.</p>
            </div>
          </div>

          {/* Summary Cards */}
          <div className="row g-3 mb-4">
            <div className="col-md-6 col-xl-3">
              <div className="summary-card">
                <div className="summary-icon blue">
                  <i className="bi bi-folder2-open"></i>
                </div>
                <p>Total Claims</p>
                <h3>{summary?.totalClaims ?? 0}</h3>
                <small>Across all markets</small>
              </div>
            </div>

            <div className="col-md-6 col-xl-3">
              <div className="summary-card">
                <div className="summary-icon orange">
                  <i className="bi bi-clock-history"></i>
                </div>
                <p>Under Review</p>
                <h3>{summary?.underReviewClaims ?? 0}</h3>
                <small>Awaiting assessment</small>
              </div>
            </div>

            <div className="col-md-6 col-xl-3">
              <div className="summary-card">
                <div className="summary-icon green">
                  <i className="bi bi-check-circle"></i>
                </div>
                <p>Approved Claims</p>
                <h3>{summary?.approvedClaims ?? 0}</h3>
                <small>Successfully approved</small>
              </div>
            </div>

            <div className="col-md-6 col-xl-3">
              <div className="summary-card">
                <div className="summary-icon purple">
                  <i className="bi bi-currency-dollar"></i>
                </div>
                <p>Total Paid</p>
<h3>₹{Number(summary?.totalPaidAmount ?? 0).toLocaleString()}</h3>                <small>Across all claims</small>
              </div>
            </div>
          </div>

          {/* Claims Table */}
      <section className="claims-section" id="claims-list">            <div className="section-header">
              <div>
                <h5>Recent Claims</h5>
                <p>Overview of recently reported claims</p>
              </div>

              <button
  className="btn btn-outline-secondary btn-sm"
  onClick={() => {
    document.getElementById('claims-list')?.scrollIntoView({
      behavior: 'smooth',
      block: 'start'
    })
  }}
>
  View All
  <i className="bi bi-arrow-right ms-2"></i>
</button>
            </div>

            <div className="table-responsive">
              <table className="table align-middle">
                <thead>
                  <tr>
                    <th>Claim Number</th>
                    <th>Claimant</th>
                    <th>Type</th>
                    <th>Market</th>
                    <th>Status</th>
                    <th>Estimated Liability</th>
                  </tr>
                </thead>

                
<tbody>
  {claims.map((claim) => (
    <tr key={claim.claimId}
        onClick={() => handleViewClaim(claim.claimId)}
        style={{ cursor: 'pointer' }}>
      <td className="claim-number">{claim.claimNumber}</td>
      <td>{claim.claimantName}</td>
      <td>{claim.claimType}</td>
      <td>{claim.marketName}</td>
      <td>
        <span
          className={`status-badge ${claim.status.toLowerCase()}`}
        >
          {claim.status}
        </span>
      </td>
      <td className="amount">
        {Number(claim.estimatedLiability).toLocaleString()}
      </td>
    </tr>
  ))}
</tbody>

              </table>
            </div>
          </section>
        </div>
      </main>
    </div>
  )
}

export default App
