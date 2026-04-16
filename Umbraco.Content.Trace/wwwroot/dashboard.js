import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { html, css, nothing } from "@umbraco-cms/backoffice/external/lit";
import { UMB_AUTH_CONTEXT } from "@umbraco-cms/backoffice/auth";

export class ContentTraceDashboard extends UmbLitElement {

  static properties = {
    _activities: { type: Array, state: true },
    _loading: { type: Boolean, state: true },
    _error: { type: String, state: true },
  };

  constructor() {
    super();
    this._activities = [];
    this._loading = true;
    this._error = "";
    this._authContext = null;

    this.consumeContext(UMB_AUTH_CONTEXT, (ctx) => {
      this._authContext = ctx;
    });
  }

  connectedCallback() {
    super.connectedCallback();
    this._fetchActivities();
  }

  async _getAuthHeaders() {
    const headers = {};
    try {
      const token = await this._authContext?.getLatestToken?.();
      if (token) {
        headers["Authorization"] = `Bearer ${token}`;
      }
    } catch {
      // If token retrieval fails, request proceeds without auth and server will 401.
    }
    return headers;
  }

  async _fetchActivities() {
    this._loading = true;
    this._error = "";

    try {
      const headers = await this._getAuthHeaders();
      const response = await fetch("/backoffice/api/content-trace/activity", { headers });

      if (!response.ok) {
        throw new Error(`Server responded with ${response.status}`);
      }

      this._activities = await response.json();
    } catch (err) {
      this._error = err.message || "Failed to load activity data.";
      this._activities = [];
    } finally {
      this._loading = false;
    }
  }

  _formatTimestamp(isoString) {
    try {
      const date = new Date(isoString);
      return date.toLocaleString(undefined, {
        year: "numeric",
        month: "short",
        day: "numeric",
        hour: "2-digit",
        minute: "2-digit",
      });
    } catch {
      return isoString;
    }
  }

  _renderActionTag(action) {
    const color = action === "Publish" ? "positive" : "default";
    const look = action === "Publish" ? "primary" : "secondary";
    return html`<uui-tag color="${color}" look="${look}">${action}</uui-tag>`;
  }

  render() {
    return html`
      <uui-box headline="Content Activity Log" header-transparent>
        <div slot="header-actions">
          <uui-button
            look="secondary"
            label="Refresh"
            @click="${this._fetchActivities}"
          >
            <uui-icon name="icon-refresh"></uui-icon>
            Refresh
          </uui-button>
        </div>

        ${this._loading ? this._renderLoading() : nothing}
        ${this._error ? this._renderError() : nothing}
        ${!this._loading && !this._error ? this._renderContent() : nothing}
      </uui-box>
    `;
  }

  _renderLoading() {
    return html`
      <div class="loading-container">
        <uui-loader></uui-loader>
        <p>Loading activity data...</p>
      </div>
    `;
  }

  _renderError() {
    return html`
      <div class="error-container">
        <p class="error-message">Error: ${this._error}</p>
        <uui-button
          look="primary"
          label="Retry"
          @click="${this._fetchActivities}"
        >
          Retry
        </uui-button>
      </div>
    `;
  }

  _renderContent() {
    if (this._activities.length === 0) {
      return html`
        <div class="empty-container">
          <p>No activity recorded yet. Save or publish some content to see it here.</p>
        </div>
      `;
    }

    return html`
      <uui-table>
        <uui-table-head>
          <uui-table-head-cell>User</uui-table-head-cell>
          <uui-table-head-cell>Content Node</uui-table-head-cell>
          <uui-table-head-cell>Action</uui-table-head-cell>
          <uui-table-head-cell>Timestamp</uui-table-head-cell>
        </uui-table-head>
        ${this._activities.map(
          (activity) => html`
            <uui-table-row>
              <uui-table-cell>${activity.userName}</uui-table-cell>
              <uui-table-cell>
                ${activity.contentNodeKey
                  ? html`<a class="node-link" href="/umbraco/section/content/workspace/document/edit/${activity.contentNodeKey}/invariant">${activity.contentNodeName}</a>`
                  : activity.contentNodeName}
              </uui-table-cell>
              <uui-table-cell>${this._renderActionTag(activity.action)}</uui-table-cell>
              <uui-table-cell>${this._formatTimestamp(activity.timestamp)}</uui-table-cell>
            </uui-table-row>
          `
        )}
      </uui-table>
    `;
  }

  static styles = css`
    :host {
      display: block;
      padding: var(--uui-size-layout-1);
    }

    .loading-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      padding: var(--uui-size-layout-3);
      gap: var(--uui-size-space-3);
    }

    .error-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      padding: var(--uui-size-layout-3);
      gap: var(--uui-size-space-3);
    }

    .error-message {
      color: var(--uui-color-danger);
      font-weight: bold;
    }

    .empty-container {
      text-align: center;
      padding: var(--uui-size-layout-3);
      color: var(--uui-color-text-alt);
    }

    uui-table {
      width: 100%;
    }

    uui-table-head-cell {
      font-weight: bold;
    }

    .node-link {
      color: var(--uui-color-interactive);
      text-decoration: none;
      font-weight: 500;
    }

    .node-link:hover {
      color: var(--uui-color-interactive-emphasis);
      text-decoration: underline;
    }
  `;
}

customElements.define("content-trace-dashboard", ContentTraceDashboard);
