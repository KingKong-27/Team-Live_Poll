// Fetch current vote counts and display container IDs
async function loadPoll(voteConfirmation = null) {
  try {
    const response = await fetch('/api/poll');
    const data = await response.json();

    const totalVotes = data.options.reduce((sum, item) => sum + item.votes, 0);
    const pollList = document.getElementById('poll-list');
    pollList.innerHTML = '';

    data.options.forEach(option => {
      const percent = totalVotes === 0 ? 0 : Math.round((option.votes / totalVotes) * 100);
      
      const row = document.createElement('div');
      row.className = 'option';
      row.innerHTML = `
        <button onclick="castVote('${option.id}')">
          <strong>${option.name}</strong>
          <span>${option.votes} votes (${percent}%)</span>
        </button>
        <div class="bar-bg">
          <div class="bar-fill" style="width: ${percent}%"></div>
        </div>
      `;
      pollList.appendChild(row);
    });

    const telemetryBox = document.getElementById('telemetry');
    telemetryBox.innerText = voteConfirmation
      ? `${voteConfirmation}\nRefreshed by Pod: ${data.servedBy}`
      : `Loaded by Pod: ${data.servedBy}`;
  } catch (err) {
    document.getElementById('telemetry').innerText = 'Error connecting to backend API.';
  }
}

// Send POST request when a user clicks a voting button
async function castVote(id) {
  const response = await fetch(`/api/vote/${id}`, { method: 'POST' });
  const result = await response.json();
  await loadPoll(`Vote saved by Pod: ${result.recordedBy}`);
}

// Load initial data when the page opens
loadPoll();
