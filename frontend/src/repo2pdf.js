import React, { useState } from 'react';

function Repo2Pdf() {
  const [repoUrl, setRepoUrl] = useState('');
  const [outputFileName, setOutputFileName] = useState('output.pdf');
  const [keepRepo, setKeepRepo] = useState(false);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState('');
  const [downloadUrl, setDownloadUrl] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setMessage('');
    setDownloadUrl('');

    try {
      const response = await fetch('/api/repo2pdf', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ repoUrl, outputFileName, keepRepo }),
      });

      if (response.ok) {
        const blob = await response.blob();
        const url = window.URL.createObjectURL(blob);
        setDownloadUrl(url);
        setMessage('PDF generated! Click the link below to download.');
      } else {
        const error = await response.text();
        setMessage('Error: ' + error);
      }
    } catch (err) {
      setMessage('Error: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <h2>Repo to PDF</h2>
      <form onSubmit={handleSubmit}>
        <div>
          <label>GitHub Repository URL:</label>
          <input
            type="text"
            value={repoUrl}
            onChange={e => setRepoUrl(e.target.value)}
            required
            pattern="^https:\/\/github.com\/[A-Za-z0-9_.-]+\/[A-Za-z0-9_.-]+$"
            placeholder="https://github.com/user/repo"
          />
        </div>
        <div>
          <label>Output File Name:</label>
          <input
            type="text"
            value={outputFileName}
            onChange={e => setOutputFileName(e.target.value)}
            required
          />
        </div>
        <div>
          <label>
            <input
              type="checkbox"
              checked={keepRepo}
              onChange={e => setKeepRepo(e.target.checked)}
            />
            Keep cloned repository
          </label>
        </div>
        <button type="submit" disabled={loading}>
          {loading ? 'Processing...' : 'Generate PDF'}
        </button>
      </form>
      {message && <div>{message}</div>}
      {downloadUrl && (
        <div>
          <a href={downloadUrl} download={outputFileName}>Download PDF</a>
        </div>
      )}
    </div>
  );
}

export default Repo2Pdf;