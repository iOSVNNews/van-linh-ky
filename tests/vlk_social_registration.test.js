'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { once } = require('node:events');
const { createIpaServer } = require('../ipa_server');

function fixture(t) {
    const dataDir = fs.mkdtempSync(path.join(os.tmpdir(), 'vlk-social-test-'));
    let instance;
    const stop = async () => {
        if (!instance?.server.listening) return;
        const closed = once(instance.server, 'close');
        instance.close();
        await closed;
    };
    t.after(async () => { await stop(); fs.rmSync(dataDir, { recursive: true, force: true }); });
    return {
        async start(registrationOpen) {
            instance = createIpaServer({
                host: '127.0.0.1', port: 0, dataDir, registrationOpen, oauthEnv: {},
                logger: { log() {}, warn() {}, error() {} }, mailer: { isConfigured: () => false, close() {} },
            });
            await once(instance.server, 'listening');
            return instance;
        },
        stop,
        async call(route, body, token) {
            const method = body === undefined ? 'GET' : 'POST';
            const response = await fetch('http://127.0.0.1:' + instance.server.address().port + '/api' + route, {
                method, headers: {
                    'Content-Type': 'application/json',
                    ...(token ? { Authorization: 'Bearer ' + token } : {}),
                },
                ...(body === undefined ? {} : { body: JSON.stringify(body) }),
            });
            return { status: response.status, body: await response.json() };
        },
    };
}

const password = 'Only-A-Local-Fixture-42';
async function register(f, identity, name) {
    const account = await f.call('/auth/account/register', { identity, password });
    assert.equal(account.status, 201);
    const token = account.body.accessToken;
    const made = await f.call('/register', {
        name, gender: 'nam', he: 'kim', mon: 'kiem',
        appearance: 'bach_van', talents: ['dao_the', 'kiem_tam', 'tu_linh'],
    }, token);
    assert.equal(made.status, 200);
    return token;
}

test('IPA users can invite and accept by game ID, then set and cancel readiness independently', async t => {
    const f = fixture(t);
    const server = await f.start(true);
    const a = await register(f, 'test_social_a', 'Tân Hải');
    const b = await register(f, 'test_social_b', 'Thanh Sơn');
    const aId = server.auth.authenticate(a).id;
    const bId = server.auth.authenticate(b).id;
    assert.match(aId, /^ipa_[A-Za-z0-9_-]{24}$/);
    assert.match(bId, /^ipa_[A-Za-z0-9_-]{24}$/);

    for (const targetId of [aId, 'bad id', { id: bId }]) {
        assert.equal((await f.call('/social/friend/request', { targetId }, a)).status, 400);
    }
    assert.equal((await f.call('/social/friend/request', { targetId: ' ' + bId + ' ' }, a)).status, 200);
    assert.equal((await f.call('/social/friend/request', { targetId: bId }, a)).status, 400);
    const pending = await f.call('/social', undefined, b);
    assert.deepEqual(pending.body.friendRequests.map(request => request.fromId), [aId]);
    assert.equal((await f.call('/social/friend/accept', { fromId: aId }, b)).status, 200);
    for (const [token, friend] of [[a, bId], [b, aId]]) {
        const social = await f.call('/social', undefined, token);
        assert.deepEqual(social.body.friends.map(card => card.userId ?? card.id), [friend]);
    }

    const created = await f.call('/party/create', {}, a);
    assert.equal(created.status, 200);
    assert.equal((await f.call('/party/join', { code: created.body.party.code }, b)).status, 200);
    const states = async token => {
        const snapshot = await f.call('/party/status', undefined, token);
        assert.equal(snapshot.status, 200);
        return Object.fromEntries(snapshot.body.party.members.map(member => [member.userId, member.ready]));
    };
    // Leader and joiner can both control, and see, their own explicit readiness.
    assert.deepEqual(await states(b), { [aId]: false, [bId]: false });
    assert.equal((await f.call('/party/ready', { ready: false }, a)).status, 200);
    assert.deepEqual(await states(a), { [aId]: false, [bId]: false });
    assert.equal((await f.call('/party/ready', { ready: true }, a)).status, 200);
    assert.equal((await f.call('/party/ready', { ready: true }, b)).status, 200);
    assert.equal((await f.call('/party/ready', { ready: 'false' }, a)).status, 400);
    assert.deepEqual(await states(b), { [aId]: true, [bId]: true });
    assert.equal((await f.call('/party/ready', { ready: false }, a)).status, 200);
    assert.deepEqual(await states(b), { [aId]: false, [bId]: true });
    assert.deepEqual(await states(a), { [aId]: false, [bId]: true });
    await f.stop();
    await f.start(true);
    const resumed = await f.call('/auth/account/login', { identity: 'test_social_a', password });
    assert.equal(resumed.status, 200);
    assert.deepEqual(await states(resumed.body.accessToken), { [aId]: false, [bId]: true });
});

test('closed registration blocks both signup routes without blocking existing accounts', async t => {
    const f = fixture(t);
    await f.start(true);
    const old = await f.call('/auth/account/register', { identity: 'existing_test', password });
    assert.equal(old.status, 201);
    await f.stop();
    const previousNodeEnv = process.env.NODE_ENV;
    const previousSignup = process.env.IPA_REGISTRATION_OPEN;
    process.env.NODE_ENV = 'production';
    delete process.env.IPA_REGISTRATION_OPEN;
    try {
        await f.start();
    } finally {
        if (previousNodeEnv === undefined) delete process.env.NODE_ENV;
        else process.env.NODE_ENV = previousNodeEnv;
        if (previousSignup === undefined) delete process.env.IPA_REGISTRATION_OPEN;
        else process.env.IPA_REGISTRATION_OPEN = previousSignup;
    }
    for (const [route, body] of [
        ['/auth/account/register', { identity: 'new_test', password }],
        ['/auth/account/register', { identity: 'new@example.test', password }],
        ['/auth/email/register', { email: 'new@example.test', password }],
    ]) {
        const response = await f.call(route, body);
        assert.equal(response.status, 403);
        assert.equal(response.body.code, 'registration_closed');
    }
    const current = await f.call('/auth/account/login', { identity: 'existing_test', password });
    assert.equal(current.status, 200);
    assert.ok(current.body.accessToken);
    assert.equal((await f.call('/auth/account/login', { identity: 'new_test', password })).status, 401);
});
