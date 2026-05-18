import axios from 'axios';

export async function buscarVideo(query) {
  const { data } = await axios.get('https://www.googleapis.com/youtube/v3/search', {
    params: {
      part: 'snippet',
      q: `${query} pesca`,
      type: 'video',
      maxResults: 1,
      relevanceLanguage: 'pt',
      regionCode: 'BR',
      key: process.env.REACT_APP_YOUTUBE_API_KEY
    }
  });

  const item = data.items?.[0];
  if (!item) return null;
  return {
    videoId: item.id.videoId,
    titulo: item.snippet.title,
    canal: item.snippet.channelTitle
  };
}
