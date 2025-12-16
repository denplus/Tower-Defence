using System.Collections.Generic;
using UnityEngine;

namespace Scripts.GamePlay
{
    public class TokenController : MonoBehaviour
    {
        [Tooltip("Frames per second at which tokens are animated.")]
        public float frameRate = 12;

        private readonly List<TokenInstance> _tokens = new();
        private float _nextFrameTime = 0;
    
        public void RegisterToken(TokenInstance tokenInstance)
        {
            if (_tokens.Contains(tokenInstance) == false)
            {
                _tokens.Add(tokenInstance);
            }
        }

        private void Update()
        {
            //if it's time for the next frame...
            if (Time.time - _nextFrameTime > 1f / frameRate)
            {
                //update all tokens with the next animation frame.
                for (var i = 0; i < _tokens.Count; i++)
                {
                    var token = _tokens[i];
                    //if token is null, it has been disabled and is no longer animated.
                    if (token != null)
                    {
                        token._renderer.sprite = token.sprites[token.frame];
                        if (token.collected && token.frame == token.sprites.Length - 1)
                        {
                            token.gameObject.SetActive(false);
                            _tokens[i] = null;
                        }
                        else
                        {
                            token.frame = (token.frame + 1) % token.sprites.Length;
                        }
                    }
                }

                //calculate the time of the next frame.
                _nextFrameTime += 1f / frameRate;
            }
        }
    }
}