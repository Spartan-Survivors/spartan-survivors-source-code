import styles from './statsCard.module.css';

function StatsCard({
  title = 'The Pillar of Autumn',
  difficulty = 'Legendary',
  difficultyIcon,
  rankIcon,
  gamertag = '',
  rank = '',
  score = 0,
  elimination = 0,
  duration = '',
  level = 0,
  weapons = [],
  perks = []
}) {
  return (
    <div className={styles.stats_card_preview}>
      <div className={styles.card_header}>
        <div>{title}</div>
        <div>
          <span>{difficulty}</span>
          <div className={styles.difficulty_chest}>
            {difficultyIcon && <img src={difficultyIcon} alt="Difficulty Icon" />}
          </div>
        </div>
      </div>
      <div className={styles.card_scoring}>
        <div>
          <div className={styles.rank_icon}>
            {rankIcon && <img src={rankIcon} alt="Rank Icon" />}
          </div>
          <div className={styles.player_info}>
            <span className={styles.player_gamertag}>{gamertag}</span>
            <span className={styles.player_rank}>{rank}</span>
          </div>
        </div>
        <div className={styles.score_section}>
          <div className={styles.score}>{score.toLocaleString('fr-FR')}</div>
          <div>Final score</div>
        </div>
      </div>
      <div className={styles.card_summary}>
        <div className={styles.stats_row_details}>
          <span>Elimination:</span>
          <span>{elimination.toLocaleString('fr-FR')}</span>
        </div>
        <div className={styles.stats_row_details}>
          <span>Duration:</span>
          <span>{duration}</span>
        </div>
        <div className={styles.stats_row_details}>
          <span>Level:</span>
          <span>{level}</span>
        </div>
      </div>
      <div className={styles.card_footer}>
        <div className={styles.weapons_list}>
          {weapons.map((w, i) => (
            <div key={i}>
              <img src={w} alt="Weapon Icon" />
            </div>
          ))}
        </div>
        <div className={styles.perks_list}>
          {perks.map((p, i) => (
            <div key={i}>
              <img src={p} alt="Perk Icon" />
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}

export default StatsCard;
