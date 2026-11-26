"""028 synthetic-v1 episode contract. No engine binding or runtime proof is claimed.

Identity dictionaries always contain index+generation. A deletion tombstones that
identity; historical native damage/kill/break/reward records keep the saved pair.
Requested commands never substitute for native execution or applied damage.
"""
from dataclasses import dataclass, field
from bisect import bisect_left
import math
import re

from owned_safety import assess_death


def identity(value):
    if not isinstance(value, dict) or set(value) != {'index', 'generation'}:
        raise ValueError('identity requires index and generation')
    if type(value['index']) is not int or value['index'] < 0 or type(value['generation']) is not int or value['generation'] < 0:
        raise ValueError('identity index/generation must be nonnegative integers')
    return value['index'], value['generation']


def label(value):
    return f'{value[0]}:{value[1]}'


def vector(value):
    if not isinstance(value, list) or len(value) != 3 or any(type(x) not in (int, float) or not math.isfinite(x) for x in value):
        raise ValueError('finite measured three-vector required')
    return value


def positive(value):
    return type(value) in (int, float) and math.isfinite(value) and value > 0


def magnitude_squared(value):
    return sum(x*x for x in vector(value))


MUTATION = re.compile(r'\b(?:kill|hurt|sethealth|setmaxhealth|healthwrite|setcurrency|addcurrency|currencywrite|givegold|setgold)\b|\b(?:m_ihealth|health|currency)\s*=', re.I)


@dataclass
class Episode:
    name: str
    subject: tuple
    target: tuple
    category: str
    life_epoch: int = 0
    observed: bool = False
    path: bool = False
    reached: bool = False
    reached_tick: int = -1
    aim: list = field(default_factory=list)
    executions: dict = field(default_factory=dict)
    applied: list = field(default_factory=list)
    kill: dict | None = None
    broken: dict | None = None
    reward: dict | None = None
    failed_encounter: bool = False


def check_episodes(fixture, records):
    failures = []
    episodes = {}
    deaths = []
    movements = []
    positions = []
    clears = []
    rewards = []
    current_incarnations = {}
    witnesses = {}
    lethal_records = {}
    index_corroboration = []
    deleted = set()
    dead_targets = set()
    writers = {}
    seen_ids = set()
    audit_complete = set()
    ai_observed = False

    def fail(code, event=None, detail=''):
        failures.append(dict(code=code, event=event.get('id') if event else None, detail=detail))

    try:
        if fixture.get('schema') != '028-synthetic-v1' or fixture.get('synthetic') is not True:
            raise ValueError('only explicitly synthetic-v1 fixtures are supported')
        actors = {identity(a['identity']): a for a in fixture['actors']}
        targets = {identity(t['identity']): t for t in fixture['targets']}
        if len(actors) != len(fixture['actors']) or len(targets) != len(fixture['targets']):
            raise ValueError('duplicate fixture identities')
        subjects = {key for key, a in actors.items() if a['role'] == 'subject'}
        if not subjects or not any(a['role'] == 'opponent' for a in actors.values()):
            raise ValueError('subject and opponent roles required')
        if any(a['role'] not in ('subject', 'opponent') or not a.get('controller') or not a.get('hero') or not a.get('perception') or len(vector(a['spawn'])) != 3 for a in actors.values()):
            raise ValueError('fixture roles/controller/hero/perception/spawn incomplete')
        if any(actors[a]['team'] != 2 for a in subjects) or any(a['team'] != 3 for a in actors.values() if a['role'] == 'opponent'):
            raise ValueError('fixture subject team2/opponent team3 required')
        camps = {c['id']: c for c in fixture['camps']}
        for camp in camps.values():
            members = [identity(x) for x in camp['members']]
            if not camp.get('campEpoch') or not identity(camp['controller']) or not camp.get('membershipSource') or len(members)!=3 or len(set(members)) != len(members) or any(m not in targets or targets[m].get('camp') != camp['id'] for m in members):
                raise ValueError('camp membership unknown/unsourced/incomplete')
            bindings=camp.get('memberLives')
            if not isinstance(bindings,list) or len(bindings)!=3:raise ValueError('camp member-life association missing')
            lives={identity(row['identity']):row['lifeEpoch'] for row in bindings}
            if set(lives)!=set(members) or any(type(life) is not int or life<0 for life in lives.values()):raise ValueError('camp member-life association invalid')
    except (ValueError, KeyError, TypeError) as error:
        return dict(pass_=False, failures=[dict(code='fixture-invalid', event=None, detail=str(error))], runtimeProof=False)

    alive = {key: True for key in actors}
    previous_tick = -1
    for ordinal, event in enumerate(records, 1):
        try:
            if not isinstance(event, dict) or not event.get('id') or event['id'] in seen_ids:
                raise ValueError('unique event identity required')
            seen_ids.add(event['id'])
            tick = event['tick']
            if type(tick) is not int or tick < 0 or tick < previous_tick:
                raise ValueError('native ticks must be nonnegative and ordered')
            previous_tick = tick
            kind = event['kind']
            channel = event['channel']
            if 'lifeEpoch' in event and (type(event['lifeEpoch']) is not int or event['lifeEpoch']<0):raise ValueError('unknown/invalid incarnation metadata')
            if kind == 'ai-state':
                ai_observed = True
                if event.get('native') is not True or not event.get('nativeSource'):
                    fail('ai-state-unproved', event)
                if event.get('enabled') is not False:
                    fail('ai-on-epoch', event)
                continue
            if kind in ('source-audit', 'command-audit'):
                if event.get('complete') is not True:
                    fail('incomplete-command-source-audit', event)
                else:
                    audit_complete.add(kind)
                for operation in event.get('operations', []):
                    if MUTATION.search(operation):
                        fail('scripted-mutation', event, operation)
                continue
            if kind == 'mutation' or event.get('scripted') is True:
                fail('scripted-mutation', event, event.get('api', kind))
                continue
            if kind == 'reward':
                rewards.append(event)  # ticket033: diagnostic only, never a028 gate
                continue
            if kind == 'deleted':
                deleted.add(identity(event['target']))
                continue
            if kind == 'respawn':
                actor = identity(event['actor'])
                if event.get('native') is not True or actor not in actors:
                    fail('unknown-respawn', event)
                else:
                    alive[actor] = True
                    dead_targets.discard(actor)
                continue
            if kind == 'camp-cleared':
                if channel != 'native-camp' or event.get('native') is not True or not event.get('nativeSource'):
                    fail('camp-terminal-not-native', event)
                else:
                    try:
                        camp=camps[event['camp']]
                        if identity(event['controller'])!=identity(camp['controller']) or event.get('campEpoch')!=camp['campEpoch']:
                            fail('camp-controller-epoch-mismatch',event)
                        else:clears.append(event) # activator stays observed/unknown; no substitution
                    except (KeyError,TypeError,ValueError):fail('camp-controller-epoch-mismatch',event)
                continue
            if kind=='modifier-diagnostic':continue
            if kind in ('observe','path','reach','aim','request','executed','applied-damage','death-witness') and event.get('target') is not None:
                tagged=identity(event['target']);current=current_incarnations.get(tagged)
                if current is not None and event.get('lifeEpoch')!=current:
                    fail('stale-or-unknown-incarnation',event,'record does not match latest observed full-handle life boundary')
                    continue
            if kind=='life-boundary':
                entity=identity(event['actor'])
                if event.get('native') is not True or not event.get('nativeSource') or type(event.get('lifeEpoch')) is not int or event['lifeEpoch']<0:
                    fail('unknown-life-boundary',event)
                else:
                    life=event['lifeEpoch']
                    if entity in current_incarnations and life<=current_incarnations[entity]:fail('stale-life-boundary',event)
                    else:current_incarnations[entity]=life
                    if entity in actors:alive[entity]=True
                continue
            if kind == 'death-witness':
                if channel=='N5_028_DIAGNOSTIC':continue
                target=identity(event['target'])
                witness=event.get('witness')
                if target not in targets and target not in actors or channel!='native-death' or event.get('native') is not True or not event.get('nativeSource') or witness not in ('OnKilled-pre','OnDeath-pre','developer-liveness'):
                    fail('death-witness-unproved',event)
                elif witness=='developer-liveness' and (event.get('serialChecked') is not True or event.get('notAliveOrInvalid') is not True):
                    fail('death-witness-unproved',event)
                else:
                    witnesses.setdefault((target,event.get('lifeEpoch',0)),[]).append(event)
                    if target in subjects:
                        alive[target]=False
                        for episode in episodes.values():
                            if episode.subject==target and episode.kill is None and episode.broken is None:episode.failed_encounter=True
                continue
            if kind in ('kill','index-kill'):
                # Index-only entity_killed is retained as corroboration, never terminal proof.
                index_corroboration.append(event)
                continue
            if kind == 'input-owner':
                actor = identity(event['actor'])
                if actor not in actors:
                    fail('unknown-input-owner-actor', event)
                    continue
                writer = event.get('writer')
                key = actor, event['command']
                old = writers.setdefault(key, writer)
                if writer != actors[actor]['controller'] or old != writer:
                    fail('competing-input-writer', event)
                continue
            if kind == 'position':
                actor = identity(event['actor'])
                if actor not in actors or event.get('native') is not True:
                    fail('position-not-native', event)
                    continue
                start, end = event['startTick'], event['endTick']
                if type(start) is not int or type(end) is not int or not 0 <= start < end <= tick:
                    raise ValueError('measured movement interval invalid')
                vector(event['position'])
                magnitude_squared(event['velocity'])
                movements.append((actor, start, end, event['velocity']))
                positions.append(event)
                continue

            actor = identity(event['actor']) if event.get('actor') is not None else None
            target = identity(event['target']) if event.get('target') is not None else None
            if kind=='applied-damage' and channel=='native-damage' and event.get('native') is True and event.get('nativeSource') and target is not None and actor is not None:
                before=event.get('healthBefore');lost=event.get('healthLost')
                if positive(before) and positive(lost) and lost>=before:
                    lethal_records.setdefault((target,event.get('lifeEpoch',0)),[]).append(event)
                if actor not in subjects:
                    continue # competing/native incoming damage is retained for unique-lethal attribution
            if actor not in subjects:
                fail('unknown-attribution', event, 'episode actor is not a manifested subject')
                continue
            if target not in targets:
                fail('wrong-stale-target', event, 'target identity absent from fixture catalog')
                continue
            name = event.get('episode')
            if not name:
                raise ValueError('episode identity required')
            episode = episodes.setdefault(name, Episode(name, actor, target, targets[target]['category'],life_epoch=event.get('lifeEpoch',0)))
            if episode.subject != actor or episode.target != target or episode.life_epoch!=event.get('lifeEpoch',0):
                fail('wrong-stale-target', event, 'episode subject/target generation changed')
                continue
            if kind in ('observe', 'path', 'reach', 'aim', 'request', 'executed'):
                if target in deleted or target in dead_targets or not alive[actor]:
                    fail('deleted-target-actuation', event)
                    continue
            if kind == 'observe':
                if channel != 'N5_COMBAT' or event.get('admitted') is not True or not event.get('scope'):
                    fail('unadmitted-observation', event)
                else:
                    episode.observed = True
            elif kind == 'path':
                length = math.dist(vector(event['from']), vector(event['to']))
                if channel != 'N5_COMBAT' or not episode.observed or event.get('complete') is not True or length > 1000:
                    fail('path-incomplete-or-unadmitted', event)
                else:
                    episode.path = True
            elif kind == 'reach':
                if channel != 'N5_COMBAT' or not episode.path or event.get('native') is not True or not event.get('rangeSource') or not 0 <= event['distance'] <= event['range']:
                    fail('reach-unproved', event)
                else:
                    episode.reached = True
                    episode.reached_tick = tick
            elif kind == 'aim':
                if channel != 'N5_COMBAT' or not episode.reached or event.get('native') is not True or event.get('atTarget') is not True or not episode.reached_tick <= event['startTick'] < event['endTick'] <= tick:
                    fail('aim-unproved', event)
                else:
                    episode.aim.append(event)
            elif kind == 'request':
                pass  # Requests are retained but never native-execution proof.
            elif kind == 'executed':
                action = event.get('action')
                developer_fire=action=='fire' and channel=='developer-execution' and event.get('native') is False and event.get('attackApplied') is True and event.get('appliedTick')==tick and bool(event.get('executionSource'))
                native_action=action in ('cast','heavy_melee') and channel=='native-execution' and event.get('native') is True and bool(event.get('nativeSource')) and event.get('ambiguous') is not True
                if action=='cast' and (event.get('ambiguous') is not False or not event.get('ability')):native_action=False
                if not episode.observed or not episode.reached or event.get('executed') is not True or not (developer_fire or native_action):
                    fail('requested-not-executed', event)
                else:
                    if writers.get((actor, event.get('command'))) != actors[actor]['controller']:
                        fail('input-ownership-unproved', event)
                    else:
                        episode.executions[event['id']] = event
            elif kind == 'pre-damage':
                pass
            elif kind == 'applied-damage':
                if channel != 'native-damage' or event.get('native') is not True or not event.get('nativeSource') or not positive(event.get('healthLost')):
                    fail('applied-damage-unproved', event)
                elif event.get('execution') not in episode.executions:
                    fail('applied-without-execution', event)
                else:
                    execution=episode.executions[event['execution']]
                    if execution['action']=='fire' and event.get('damageSource')!='bullet':fail('damage-execution-source-mismatch',event)
                    elif execution['action']=='cast' and (not execution.get('ability') or event.get('ability')!=execution['ability']):fail('damage-execution-source-mismatch',event)
                    else:episode.applied.append(event)
            elif kind == 'break':
                if episode.category != 'heavy_box' or event.get('heavyOnly') is not True or target in dead_targets or channel != 'native-break' or event.get('native') is not True or not event.get('nativeSource') or event.get('execution') not in episode.executions or episode.executions[event['execution']]['action'] != 'heavy_melee':
                    fail('heavy-break-unproved', event)
                else:
                    episode.broken = event
                    dead_targets.add(target)
            else:
                fail('unknown-event-kind', event, kind)
        except (ValueError, KeyError, TypeError) as error:
            fail('malformed-event', event if isinstance(event, dict) else None, f'row {ordinal}: {error}')

    # Derive attributed deaths from full-generation native values, never index-only events.
    def death_proof(target,subject,life_epoch=0):
        key=(target,life_epoch);lethal=lethal_records.get(key,[]);owners={identity(row['actor']) for row in lethal}
        if len(owners)>1:return None,'ambiguous-lethal-records'
        matching=[row for row in lethal if identity(row['actor'])==subject]
        if not matching:return None,'subject-lethal-damage-missing'
        if not witnesses.get(key):return None,'generation-death-witness-missing'
        hit=matching[0]
        category=targets.get(target,{}).get('category','hero' if target in actors else 'unknown')
        native_class='neutral' if category=='camp_member' else category
        fallback_eligible=fixture.get('deathOutputDelivery',{}).get(native_class)=='not-delivered'
        compatible=[row for row in witnesses[key] if row.get('witness')!='developer-liveness' or fallback_eligible and row.get('callbackSequence',-1)>hit.get('callbackSequence',float('inf'))]
        if not compatible:return None,'generation-death-witness-missing'
        proof=dict(hit,kind='attributed-kill',witness=compatible[0]['id'],attribution='unique lethal DamageTaken + full-handle death witness')
        return proof,None
    for episode in episodes.values():
        if episode.category=='heavy_box':continue
        proof,error=death_proof(episode.target,episode.subject,episode.life_epoch)
        if proof is not None and any(row['id']==proof['id'] for row in episode.applied):
            episode.kill=proof;episode.failed_encounter=False;dead_targets.add(episode.target)
        elif error:fail(error,detail=episode.name)
    for (target,life_epoch),observed_witnesses in witnesses.items():
        if target not in subjects:continue
        owners={identity(row['actor']) for row in lethal_records.get((target,life_epoch),[])}
        if len(owners)!=1:
            fail('unknown-or-scripted-death',detail='subject generation death lacks unique lethal actor')
            continue
        owner=next(iter(owners));proof,error=death_proof(target,owner,life_epoch)
        cause='combat' if owner in actors else 'structure' if targets.get(owner,{}).get('category')=='structure' else proof.get('actorCategory','unknown') if proof else 'unknown'
        disposition=assess_death('subject',cause,policy='028')
        if proof is None:fail(error or 'unknown-or-scripted-death')
        elif cause=='structure':fail('structure-death',proof)
        elif cause!='combat':fail('unknown-or-scripted-death',proof)
        deaths.append(dict(actor=label(target),event=proof['id'] if proof else None,lifeEpoch=life_epoch,disposition=disposition))
    if not ai_observed:
        fail('ai-epoch-evidence-missing')
    if audit_complete != {'source-audit', 'command-audit'}:
        fail('incomplete-command-source-audit')
    matrix = {s: dict(trooper=[], camp=[], hero=[], heavy_box=[]) for s in subjects}
    # Merge observed moving intervals once, then join aim intervals by binary search.
    moving = {}
    for actor in actors:
        intervals = sorted((start, end) for a, start, end, velocity in movements if a == actor and magnitude_squared(velocity) > 0)
        merged = []
        for start, end in intervals:
            if merged and start <= merged[-1][1]:
                merged[-1] = (merged[-1][0], max(merged[-1][1], end))
            else:
                merged.append((start, end))
        moving[actor] = ([x[0] for x in merged], merged)

    def aimed_while_moving(episode):
        if not episode.executions:
            return False
        executed_at = min((episode.executions[e['execution']]['tick'] for e in episode.applied), default=-1)
        starts, intervals = moving[episode.subject]
        for aim in episode.aim:
            if aim['endTick'] > executed_at:
                continue
            index = bisect_left(starts, aim['endTick'])-1
            if index >= 0 and intervals[index][1] > aim['startTick']:
                return True
        return False
    member_kills = {}
    episode_rows = []
    for episode in episodes.values():
        aim_moving = aimed_while_moving(episode)
        target = targets[episode.target]
        success = False
        if episode.failed_encounter:
            disposition = 'FAILED_ENCOUNTER'
        elif episode.category == 'heavy_box':
            success = bool(episode.observed and episode.reached and episode.executions and episode.broken)
            disposition = 'PASS' if success else 'INCOMPLETE'
            if success:
                matrix[episode.subject]['heavy_box'].append(episode.name)
        else:
            success = bool(episode.kill and episode.applied and episode.executions and episode.reached and aim_moving)
            disposition = 'PASS' if success else 'INCOMPLETE'
            if episode.kill and not aim_moving:
                fail('stationary-aim', episode.kill, episode.name)
            if success:
                if episode.category == 'trooper':
                    matrix[episode.subject]['trooper'].append(episode.name)
                elif episode.category == 'hero':
                    if episode.target not in actors or actors[episode.target]['role'] != 'opponent':
                        fail('hero-opponent-role-unproved', episode.kill)
                    else:
                        matrix[episode.subject]['hero'].append(episode.name)
                elif episode.category == 'camp_member':
                    member_kills[episode.subject, episode.target,episode.life_epoch] = episode.kill
        episode_rows.append(dict(episode=episode.name, subject=label(episode.subject), target=label(episode.target), category=episode.category,
                                 disposition=disposition, aimWhileMoving=aim_moving, appliedDamageRecords=len(episode.applied), deleted=episode.target in deleted))
    for clear in clears:
        try:
            camp = camps[clear['camp']]
            members = [identity(x) for x in camp['members']]
            member_lives={identity(row['identity']):row['lifeEpoch'] for row in camp['memberLives']}
            eligible=[subject for subject in subjects if all((subject,m,member_lives[m]) in member_kills and member_kills[subject,m,member_lives[m]]['tick']<=clear['tick'] for m in members)]
            if len(eligible)!=1:
                fail('partial-camp',clear,'one subject must have all immutable-epoch member kills by clear tick; activator is not attribution')
            else:matrix[eligible[0]]['camp'].append(clear['camp'])
        except (ValueError, KeyError, TypeError):
            fail('unknown-attribution', clear, 'unknown camp/controller/epoch identity')
    for subject, categories in matrix.items():
        for category, successes in categories.items():
            if not successes:
                fail('category-missing', detail=f'{label(subject)}:{category}')
    reward_diagnostics=[]
    for reward in rewards:
        proved=False
        try:
            actor=identity(reward['actor']);target=identity(reward['target']);episode=episodes.get(reward.get('episode'))
            proved=bool(episode and episode.category=='heavy_box' and episode.subject==actor and episode.target==target and episode.broken
                        and reward.get('channel')=='native-reward' and reward.get('native') is True and reward.get('nativeSource')
                        and reward.get('breakEvent')==episode.broken['id'] and positive(reward.get('amount')))
        except (ValueError,KeyError,TypeError):pass
        reward_diagnostics.append(dict(event=reward.get('id'),status='attributed' if proved else 'unknown',amount=reward.get('amount') if proved else None,gate=False,ticket='033'))
    return dict(pass_=not failures, failures=failures, episodes=episode_rows, subjectDeaths=deaths,
                matrix={label(s): categories for s, categories in matrix.items()}, positions=positions,
                rewardDiagnostics=reward_diagnostics,rewardScope='report-only; native reward attribution is ticket033',
                runtimeProof=False, scope='synthetic contract only; actual native adapters/delivery and runtime acceptance remain unproved')
