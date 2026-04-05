import { useEffect, useState, useRef } from "preact/hooks";
import CountUp from "react-countup";
import styles from "./index.module.css";

import Modal from "../../components/modalComponent.jsx";
import Button from "../../components/base/button";
import PausePartial from "../../components/partials/Pause/pausePartial";
import LevelUpPartial from "../../components/partials/LevelUp/levelUpPartial";
import GameOverPartial from "../../components/partials/GameOver/gameOverPartial";
import VictoryPartial from "../../components/partials/Victory/victoryPartial";

import globalStore from '../../globalStore.js';
import { applyGlobalCursor } from '../../helpers/utils.js';
import { pauseAction, forceUpdateHUDAction, getPlayerDataAction } from "../../helpers/api";

function HUD() {
  // State variables for HUD elements
  const [activeControlsType, setActiveControlsType] = useState(globalStore.controlsType.value);
  const [xpContent, setXpContent] = useState(0);
  // @ts-ignore
  const [levelContent, setLevelContent] = useState(1);
  const [shieldContent, setShieldContent] = useState(100);
  const [healthContent, setHealthContent] = useState(100);
  const [meleePercentage, setMeleePercentage] = useState(0);
  const [overshieldContent, setOvershieldContent] = useState(0);
  const [timerContent, setTimerContent] = useState("0:00");
  const [scoreContent, setScoreContent] = useState(0);
  
  const [healthOverlayActive, setHealthOverlayActive] = useState(false);
  const previousHealthRef = useRef(100);

  const [shieldOverlayActive, setShieldOverlayActive] = useState(false);
  const previousShieldRef = useRef(100);

  const [pauseOpen, setPauseOpen] = useState(false);

  const [gameOverOpen, setGameOverOpen] = useState(false);
  const [gameOverData, setGameOverData] = useState({});

  const [victoryOpen, setVictoryOpen] = useState(false);
  const [victoryData, setVictoryData] = useState({});

  const [levelUpOpen, setLevelUpOpen] = useState(false);
  const [levelUpRewards, setLevelUpRewards] = useState([]);

  const [dropsAngle, setDropsAngle] = useState([]);
  const [bossesHealth, setBossesHealth] = useState([]);
  const [loadout, setLoadout] = useState({Weapons: [], Perks: []});

  const [healthColor, setHealthColor] = useState('radial-gradient(transparent 50%, red)');
  const [shieldColor, setShieldColor] = useState('radial-gradient(transparent 50%, #FAFF28)');
  const [overshieldColor, setOvershieldColor] = useState('#09FE14');

  const [showOverlayEffect, setShowOverlayEffect] = useState(false);
  const [overlayEffectColor, setOverlayEffectColor] = useState('rgba(0, 0, 0, 0)');
  const [overlayFadeOut, setOverlayFadeOut] = useState(false);
  const currentEffectRef = useRef(null);

  const [playerScreenPosition, setPlayerScreenPosition] = useState({ x: 0, y: 0 });
  const [playerScreenOrientation, setPlayerScreenOrientation] = useState(0);
  const playerWeaponCursorRef = useRef('');

  useEffect(() => {
    // Force the HUD to re-render whenever the input type changes
    const unsubscribe = globalStore.controlsType.subscribe(() => {
      setActiveControlsType(globalStore.controlsType.value);
    });

    return () => {
      unsubscribe();
    };
  }, []);

  useEffect(() => {
    // HUD event listeners
    const handleXP = (e) => {
      // @ts-ignore
      setXpContent(e.detail.xp);
    }
    window.addEventListener('xp', handleXP, false);

    const handleLevel = (e) => {
      // @ts-ignore
      setLevelContent(e.detail.level);
    }
    window.addEventListener('level', handleLevel, false);

    const handleMelee = (e) => {
      const newMeleeProgress = e.detail.melee;
      setMeleePercentage(106.8 * (1 - (newMeleeProgress / 100)));
    }
    window.addEventListener('melee', handleMelee, false);

    const handleShield = (e) => {
      const newShield = parseFloat((e.detail.shield * 100).toFixed(2));

      if (newShield > 3 && newShield < previousShieldRef.current && !shieldOverlayActive) {
        setShieldOverlayActive(true);
        setTimeout(() => setShieldOverlayActive(false), 450);
      }

      previousShieldRef.current = newShield;
      setShieldContent(newShield);
    }
    window.addEventListener('shield', handleShield, false);

    const handleOvershield = (e) => {
      setOvershieldContent(e.detail.shield * 100);
    }
    window.addEventListener('overshield', handleOvershield, false);

    const handleHealth = (e) => {
      const newHealth = parseFloat((e.detail.health * 100).toFixed(2));

      if (newHealth > 5 && newHealth < previousHealthRef.current && !healthOverlayActive) {
        setHealthOverlayActive(true);
        setTimeout(() => setHealthOverlayActive(false), 450);
      }

      previousHealthRef.current = newHealth;
      setHealthContent(newHealth);
    }
    window.addEventListener('health', handleHealth, false);

    const handleTimer = (e) => {
      // @ts-ignore
      setTimerContent(e.detail.timer);
    }
    window.addEventListener('timer', handleTimer, false);

    const handleScore = (e) => {
      // @ts-ignore
      setScoreContent(parseInt(e.detail.score, 10));
    }
    window.addEventListener('score', handleScore, false);

    // Pause event listener
    const handlePause = (e) => {
      setPauseOpen(true);
      applyGlobalCursor(globalStore.customCursor);
    }
    window.addEventListener('pause', handlePause, false);

    const handleResume = (e) => {
      setPauseOpen(false);
      applyGlobalCursor(playerWeaponCursorRef.current, 25, 25, 50, 50);
    }
    window.addEventListener('resume', handleResume, false);

    // Level up event listener
    const handleLevelup = (e) => {
      // @ts-ignore
      setLevelUpRewards(e.detail.rewards);
      setLevelUpOpen(true);
      applyGlobalCursor(globalStore.customCursor);
    }
    window.addEventListener('levelup', handleLevelup, false);

    const handleGameover = (e) => {
      // @ts-ignore
      setGameOverData(e.detail.data);
      setGameOverOpen(true);
      applyGlobalCursor(globalStore.customCursor);
    }
    window.addEventListener('gameover', handleGameover, false);

    const handleVictory = (e) => {
      // @ts-ignore
      setVictoryData(e.detail.data);
      setVictoryOpen(true);
      applyGlobalCursor(globalStore.customCursor);
    }
    window.addEventListener('victory', handleVictory, false);

    const handleDropAngle = (e) => {
      // @ts-ignore
      var id = e.detail.id;
      // @ts-ignore
      var angle = e.detail.angle;

      setDropsAngle((oldArray) => {
        const index = oldArray.findIndex((item) => item.id === id);
        if (index === -1) return [...oldArray, { id, angle }];
        else
          return Object.values({
            ...oldArray,
            [index]: { ...oldArray[index], id, angle },
          });
      });
    }
    window.addEventListener('dropAngle', handleDropAngle, false);

    const handleDropDelete = (e) => {
      setDropsAngle((oldArray) =>
        // @ts-ignore
        Object.values(oldArray.filter((item) => item.id !== e.detail.id)),
      );
    }
    window.addEventListener('dropDelete', handleDropDelete, false);
    
    const handleBossHealth = (e) => {
      const { id, x, y, virtualWidth, virtualHeight, offset, health } = e.detail;

      const scaleX = window.innerWidth / virtualWidth;
      const scaleY = window.innerHeight / virtualHeight;

      const fx = x * scaleX;
      const fy = y * scaleY;

      setBossesHealth((oldArray) => {
        // If health <= 0, remove the boss
        if (health <= 0) {
          return oldArray.filter((b) => b.id !== id);
        }

        const index = oldArray.findIndex((b) => b.id === id);

        if (index === -1) {
          // Add new boss
          return [...oldArray, { id, x: fx, y: fy, offset, health }];
        } else {
          // Update existing boss
          const updated = [...oldArray];
          updated[index] = { ...updated[index], x: fx, y: fy, offset, health };
          return updated;
        }
      });
    }
    window.addEventListener('bossHealth', handleBossHealth, false);

    const handleOverlayEffect = (e) => {
      const { effectName, r, g, b, a } = e.detail;

      currentEffectRef.current = effectName;

      setOverlayEffectColor(`rgba(${r}, ${g}, ${b}, ${a})`);
      setOverlayFadeOut(false);
      setShowOverlayEffect(true);
    };
    window.addEventListener('overlayEffect', handleOverlayEffect, false);

    const handleStopOverlayEffect = (e) => {
      const { effectName } = e.detail;

      if (currentEffectRef.current !== effectName) return;

      setOverlayFadeOut(true); // Start fade
      setTimeout(() => {
        // After fade completes (500ms), remove it
        setShowOverlayEffect(false);
      }, 500);
    };
    window.addEventListener('stopOverlayEffect', handleStopOverlayEffect, false);

    const handlePlayerScreenPosition = (e) => {
      const { x, y, virtualWidth, virtualHeight } = e.detail;
      const scaleX = window.innerWidth / virtualWidth;
      const scaleY = window.innerHeight / virtualHeight;

      const fx = x * scaleX;
      const fy = y * scaleY;

      setPlayerScreenPosition({ x: fx, y: fy });
    }
    window.addEventListener('playerScreenPosition', handlePlayerScreenPosition, false);

    const handlePlayerOrientation = (e) => {
      const { rotation } = e.detail;
      setPlayerScreenOrientation(rotation);
    }
    window.addEventListener('playerOrientation', handlePlayerOrientation, false);

    const handleLoadout = (e) => {
      // @ts-ignore
      setLoadout(e.detail.loadout);
    }
    window.addEventListener('loadout', handleLoadout, false);

    // Player colors
    const loadPlayerData = async () => {
      const data = await getPlayerDataAction();
      if (data) {
        const p = JSON.parse(data);
        setHealthColor(`radial-gradient(transparent 50%, ${ p.HealthColor })`);
        setShieldColor(`radial-gradient(transparent 50%, ${ p.ShieldColor })`);
        setOvershieldColor(p.OvershieldColor);

        playerWeaponCursorRef.current = p.WeaponCursor;
        applyGlobalCursor(p.WeaponCursor, 25, 25, 50, 50); // Apply weapon cursor
      }
    };
    loadPlayerData();

    // Force update
    forceUpdateHUDAction();

    return () => {
      window.removeEventListener('xp', handleXP, false);
      window.removeEventListener('level', handleLevel, false);
      window.removeEventListener('shield', handleShield, false);
      window.removeEventListener('melee', handleMelee, false);
      window.removeEventListener('overshield', handleOvershield, false);
      window.removeEventListener('health', handleHealth, false);
      window.removeEventListener('timer', handleTimer, false);
      window.removeEventListener('score', handleScore, false);
      window.removeEventListener('pause', handlePause, false);
      window.removeEventListener('resume', handleResume, false);
      window.removeEventListener('levelup', handleLevelup, false);
      window.removeEventListener('gameover', handleGameover, false);
      window.removeEventListener('victory', handleVictory, false);
      window.removeEventListener('dropAngle', handleDropAngle, false);
      window.removeEventListener('dropDelete', handleDropDelete, false);
      window.removeEventListener('bossHealth', handleBossHealth, false);
      window.removeEventListener('overlayEffect', handleOverlayEffect, false);
      window.removeEventListener('stopOverlayEffect', handleStopOverlayEffect, false);
      window.removeEventListener('playerScreenPosition', handlePlayerScreenPosition, false);
      window.removeEventListener('playerOrientation', handlePlayerOrientation, false);
      window.removeEventListener('loadout', handleLoadout, false);
    };
  }, []);

  const onCloseLevelUp = () => {
    setLevelUpOpen(false);
    setLevelUpRewards([]);
    applyGlobalCursor(playerWeaponCursorRef.current, 25, 25, 50, 50); // Apply weapon cursor
  };

  return (
    <>
      {/* HUD effects */}
      {showOverlayEffect && <div className={`${styles.overlay} ${overlayFadeOut ? styles.fadeOut : ''}`} style={{ background: overlayEffectColor }}></div>}

      {healthContent < 30 && shieldContent <= 1 && (
        <div className={styles.lowHealthOverlay} style={{ background: healthColor }}></div>
      )}
      {healthOverlayActive && <div className={styles.healthDamageOverlay} style={{ background: healthColor }}></div>}
      {shieldOverlayActive && <div className={styles.shieldDamageOverlay} style={{ background: shieldColor }}></div>}

      <div className={styles.page}>
        <div className={`${styles.hudContainer} ${styles.hudTop}`}>
          <div className={styles.hudContainerBlock}>
            <span className={`${styles.pageScore} ${styles.hudTimer}`}>
              {timerContent}
            </span>
          </div>
          <img src="./hud/hud-top.svg" />
          <div className={styles.hudContainerBlock}>
            <CountUp
              className={`${styles.pageScore} ${styles.hudScore}`}
              end={scoreContent}
              preserveValue={true}
              useGrouping={false}
            />
          </div>
        </div>
        
        <div className={styles.hudXpProgress}>
          <div style={{ width: levelUpOpen ? "100%" : xpContent + "%" }}></div>
        </div>

        <div className={styles.loadout}>
          <div className={styles.loadoutWeapons}>
            {loadout.Weapons.map(data => data.Img ? <img alt="Weapon" className={styles.loadoutDiv} src={data.Img} /> : <div className={styles.loadoutDiv}></div>)}
          </div>
          <div className={styles.loadoutPerks}>
            {loadout.Perks.map(data => data.Img ? <img alt="Weapon" className={styles.loadoutDiv} src={data.Img} /> : <div className={styles.loadoutDiv}></div>)}
          </div>
        </div>

            {!globalStore.isDesktop.value &&
              <Button
                className={`rounded secondary ${styles.pauseBtn}`}
                onClick={() => pauseAction()}
              >
                <img alt="Pause" src="./icons/pause.svg" />
              </Button>
            }
            <div
              className={styles.meleeCooldownBtn}
              onClick={() => {}}
            >
              <svg viewBox="0 0 36 36" className={styles.circularProgress}>
                <path
                  className={styles.circularProgressProgress}
                  strokeDasharray="106.8"
                  strokeDashoffset={meleePercentage}
                  d="
                    M18 1
                    A17 17 0 0 0 1 18
                    A17 17 0 0 0 18 35
                    A17 17 0 0 0 35 18
                    A17 17 0 0 0 18 1
                  "
                />
              </svg>
              <img alt="Bolt" src="./icons/bolt.svg" className={styles.meleeCooldownBtnSvg} />
            </div>

        <h3 className={styles.levelDiv}>Level: {levelContent}</h3>
        <div className={`${styles.hudContainer} ${styles.hudBottom}`}>
          <div className={styles.hudContainerBlock}></div>
          <img src="./hud/hud-bottom.svg" />
          <div className={styles.hudContainerBlock}></div>
        </div>

        {dropsAngle.map((drop) => (
          <div
            key={drop.id}
            className={styles.dropIndicatorContainer}
            style={{
              transform: `translate(-50%, -50%) rotate(${drop.angle}rad)`,
            }}
          >
            <img className={styles.dropIndicator} src="./hud/drop-icon.svg" />
          </div>
        ))}

        {bossesHealth.map((boss) => (
          <div
            key={boss.id}
            className={styles.bossHealthWrapper}
            style={{
              position: "fixed",
              left: boss.x,
              top: `calc(${boss.y}px + ${boss.offset}rem)`,
              zIndex: -1,
              transform: "translateX(-50%)",
              pointerEvents: "none",
            }}
          >
            <div className={styles.bossHealthBar}>
              <div
                className={styles.bossHealthProgress}
                style={{ width: (boss.health * 100) + "%" }}
              ></div>
            </div>
          </div>
        ))}

        <div
          className={styles.hudWrapper}
          style={{
            position: "fixed",
            left: playerScreenPosition.x,
            top: playerScreenPosition.y,
            pointerEvents: "none",
          }}
        >
          <div className={styles.shieldBar}>
            <div
              className={styles.shieldBarProgress}
              style={{ width: shieldContent + "%" }}
            ></div>
          </div>

          {overshieldContent > 0 &&
            <div className={styles.overshieldBar}>
              <div
                className={styles.shieldBarProgress}
                style={{ width: overshieldContent + "%", backgroundColor: overshieldColor }}
              ></div>
            </div>
          }

          <div className={styles.lifeBar}>
            <div
              className={`${styles.lifeBarProgress} ${healthContent <= 30 ? styles.lifeBarProgressRed : healthContent <= 60 ? styles.lifeBarProgressYellow : ""}`}
              style={{ width: healthContent + "%" }}
            ></div>
          </div>
        </div>

        {activeControlsType === 1 && (
          <div
            style={{
              position: "fixed",
              left: playerScreenPosition.x,
              top: playerScreenPosition.y,
              pointerEvents: "none",
              width: 400,
              height: 400,
              marginLeft: -200,
              marginTop: -200,
              display: "flex",
              alignItems: "center",
              justifyContent: "center",
            }}
          >
            {/* Cursor indicator as image */}
            {(() => {
              const radius = 200;
              const indicatorSize = 50; // Adjust size as needed for your cursor image
              const angle = playerScreenOrientation || 0;

              const cx = radius + Math.cos(angle) * radius - indicatorSize / 2;
              const cy = radius + Math.sin(angle) * radius - indicatorSize / 2;

              return (
                playerWeaponCursorRef.current && (
                  <img
                    src={playerWeaponCursorRef.current}
                    alt="Cursor"
                    style={{
                      position: "absolute",
                      width: indicatorSize,
                      height: indicatorSize,
                      left: cx,
                      top: cy,
                      pointerEvents: "none",
                      userSelect: "none",
                    }}
                    draggable={false}
                  />
                )
              );
            })()}
          </div>
        )}
      </div>

      <Modal
        id="level-up-modal"
        show={levelUpOpen}
        zIndex={2}
        handleClose={onCloseLevelUp}
        setFocusKey={"BUTTON_FIRST"}
        width={384}
      >
        <LevelUpPartial
          levelUpRewards={levelUpRewards}
        />
      </Modal>

      <Modal id="game-over-modal" show={gameOverOpen} setFocusKey={"BUTTON_FIRST"} width={584}>
        <GameOverPartial isVisible={gameOverOpen} data={gameOverData} />
      </Modal>

      <Modal id="victory-modal" show={victoryOpen} setFocusKey={"BUTTON_FIRST"} width={584}>
        <VictoryPartial isVisible={victoryOpen} data={victoryData} />
      </Modal>

      <Modal id="pause-modal" show={pauseOpen} setFocusKey={"BUTTON_FIRST"}>
        <PausePartial isVisible={pauseOpen} />
      </Modal>
    </>
  );
}

export default HUD;
