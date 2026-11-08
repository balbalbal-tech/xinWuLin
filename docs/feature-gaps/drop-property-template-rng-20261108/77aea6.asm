  77aea6:	55                   	push   rbp
  77aea7:	48 89 e5             	mov    rbp,rsp
  77aeaa:	53                   	push   rbx
  77aeab:	48 81 ec 58 01 00 00 	sub    rsp,0x158
  77aeb2:	48 89 bd b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rdi
  77aeb9:	89 b5 b4 fe ff ff    	mov    DWORD PTR [rbp-0x14c],esi
  77aebf:	89 95 b0 fe ff ff    	mov    DWORD PTR [rbp-0x150],edx
  77aec5:	89 8d ac fe ff ff    	mov    DWORD PTR [rbp-0x154],ecx
  77aecb:	44 89 85 a8 fe ff ff 	mov    DWORD PTR [rbp-0x158],r8d
  77aed2:	4c 89 8d a0 fe ff ff 	mov    QWORD PTR [rbp-0x160],r9
  77aed9:	8b 8d ac fe ff ff    	mov    ecx,DWORD PTR [rbp-0x154]
  77aedf:	8b 95 b0 fe ff ff    	mov    edx,DWORD PTR [rbp-0x150]
  77aee5:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  77aeeb:	89 c6                	mov    esi,eax
  77aeed:	48 8b 05 6c 27 71 01 	mov    rax,QWORD PTR [rip+0x171276c]        # 1e8d660
  77aef4:	48 89 c7             	mov    rdi,rax
  77aef7:	e8 c6 16 01 00       	call   78c5c2
  77aefc:	48 8d 95 c0 fe ff ff 	lea    rdx,[rbp-0x140]
  77af03:	b9 22 00 00 00       	mov    ecx,0x22
  77af08:	48 89 d7             	mov    rdi,rdx
  77af0b:	48 89 c6             	mov    rsi,rax
  77af0e:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  77af11:	48 89 f0             	mov    rax,rsi
  77af14:	48 89 fa             	mov    rdx,rdi
  77af17:	8b 08                	mov    ecx,DWORD PTR [rax]
  77af19:	89 0a                	mov    DWORD PTR [rdx],ecx
  77af1b:	48 83 c2 04          	add    rdx,0x4
  77af1f:	48 83 c0 04          	add    rax,0x4
  77af23:	8b 8d ac fe ff ff    	mov    ecx,DWORD PTR [rbp-0x154]
  77af29:	8b 95 b0 fe ff ff    	mov    edx,DWORD PTR [rbp-0x150]
  77af2f:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  77af35:	89 c6                	mov    esi,eax
  77af37:	48 8b 05 22 27 71 01 	mov    rax,QWORD PTR [rip+0x1712722]        # 1e8d660
  77af3e:	48 89 c7             	mov    rdi,rax
  77af41:	e8 32 17 01 00       	call   78c678
  77af46:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  77af4a:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77af51:	48 89 c7             	mov    rdi,rax
  77af54:	e8 01 fe fc ff       	call   74ad5a
  77af59:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  77af5f:	0f b6 d0             	movzx  edx,al
  77af62:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77af69:	89 d6                	mov    esi,edx
  77af6b:	48 89 c7             	mov    rdi,rax
  77af6e:	e8 bf 1f fd ff       	call   74cf32
  77af73:	8b 85 b0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x150]
  77af79:	0f b6 d0             	movzx  edx,al
  77af7c:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77af83:	89 d6                	mov    esi,edx
  77af85:	48 89 c7             	mov    rdi,rax
  77af88:	e8 db 1f fd ff       	call   74cf68
  77af8d:	8b 85 ac fe ff ff    	mov    eax,DWORD PTR [rbp-0x154]
  77af93:	0f b7 d0             	movzx  edx,ax
  77af96:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77af9d:	89 d6                	mov    esi,edx
  77af9f:	48 89 c7             	mov    rdi,rax
  77afa2:	e8 f7 1f fd ff       	call   74cf9e
  77afa7:	48 8d 95 c0 fe ff ff 	lea    rdx,[rbp-0x140]
  77afae:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77afb5:	48 89 d6             	mov    rsi,rdx
  77afb8:	48 89 c7             	mov    rdi,rax
  77afbb:	e8 16 20 fd ff       	call   74cfd6
  77afc0:	bf 00 00 00 00       	mov    edi,0x0
  77afc5:	e8 0e 0a cd ff       	call   44b9d8
  77afca:	89 c2                	mov    edx,eax
  77afcc:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77afd3:	89 d6                	mov    esi,edx
  77afd5:	48 89 c7             	mov    rdi,rax
  77afd8:	e8 4f 21 fd ff       	call   74d12c
  77afdd:	8b 85 6c ff ff ff    	mov    eax,DWORD PTR [rbp-0x94]
  77afe3:	89 c2                	mov    edx,eax
  77afe5:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77afec:	66 89 90 cc 04 00 00 	mov    WORD PTR [rax+0x4cc],dx
  77aff3:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  77affa:	48 83 c0 20          	add    rax,0x20
  77affe:	ba 00 00 00 00       	mov    edx,0x0
  77b003:	48 89 c6             	mov    rsi,rax
  77b006:	48 8b 05 db 19 71 01 	mov    rax,QWORD PTR [rip+0x17119db]        # 1e8c9e8
  77b00d:	48 89 c7             	mov    rdi,rax
  77b010:	e8 55 80 d3 ff       	call   4b306a
  77b015:	48 8b 95 a0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x160]
  77b01c:	89 82 60 05 00 00    	mov    DWORD PTR [rdx+0x560],eax
  77b022:	8b 95 68 ff ff ff    	mov    edx,DWORD PTR [rbp-0x98]
  77b028:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b02f:	89 90 d0 04 00 00    	mov    DWORD PTR [rax+0x4d0],edx
  77b035:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  77b038:	89 c2                	mov    edx,eax
  77b03a:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b041:	66 89 50 74          	mov    WORD PTR [rax+0x74],dx
  77b045:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  77b048:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b04f:	89 90 78 05 00 00    	mov    DWORD PTR [rax+0x578],edx
  77b055:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  77b058:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b05f:	89 90 7c 05 00 00    	mov    DWORD PTR [rax+0x57c],edx
  77b065:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b06c:	66 c7 80 e8 04 00 00 	mov    WORD PTR [rax+0x4e8],0x4
  77b073:	04 00
  77b075:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  77b078:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b07f:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  77b085:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  77b088:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b08f:	89 90 ac 00 00 00    	mov    DWORD PTR [rax+0xac],edx
  77b095:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  77b098:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b09f:	89 90 b0 00 00 00    	mov    DWORD PTR [rax+0xb0],edx
  77b0a5:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77b0a8:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b0af:	89 90 b4 00 00 00    	mov    DWORD PTR [rax+0xb4],edx
  77b0b5:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  77b0b8:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b0bf:	89 90 b8 00 00 00    	mov    DWORD PTR [rax+0xb8],edx
  77b0c5:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  77b0c8:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b0cf:	89 90 bc 00 00 00    	mov    DWORD PTR [rax+0xbc],edx
  77b0d5:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b0dc:	48 05 fc 01 00 00    	add    rax,0x1fc
  77b0e2:	ba d0 02 00 00       	mov    edx,0x2d0
  77b0e7:	be 00 00 00 00       	mov    esi,0x0
  77b0ec:	48 89 c7             	mov    rdi,rax
  77b0ef:	e8 74 01 cd ff       	call   44b268
  77b0f4:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b0fb:	48 05 5a 05 00 00    	add    rax,0x55a
  77b101:	ba 06 00 00 00       	mov    edx,0x6
  77b106:	be 00 00 00 00       	mov    esi,0x0
  77b10b:	48 89 c7             	mov    rdi,rax
  77b10e:	e8 55 01 cd ff       	call   44b268
  77b113:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b11a:	48 05 54 05 00 00    	add    rax,0x554
  77b120:	ba 06 00 00 00       	mov    edx,0x6
  77b125:	be 00 00 00 00       	mov    esi,0x0
  77b12a:	48 89 c7             	mov    rdi,rax
  77b12d:	e8 36 01 cd ff       	call   44b268
  77b132:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b139:	48 05 3c 06 00 00    	add    rax,0x63c
  77b13f:	ba 06 00 00 00       	mov    edx,0x6
  77b144:	be 00 00 00 00       	mov    esi,0x0
  77b149:	48 89 c7             	mov    rdi,rax
  77b14c:	e8 17 01 cd ff       	call   44b268
  77b151:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b158:	48 05 42 06 00 00    	add    rax,0x642
  77b15e:	ba 10 00 00 00       	mov    edx,0x10
  77b163:	be 00 00 00 00       	mov    esi,0x0
  77b168:	48 89 c7             	mov    rdi,rax
  77b16b:	e8 f8 00 cd ff       	call   44b268
  77b170:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b177:	48 05 54 06 00 00    	add    rax,0x654
  77b17d:	ba 90 00 00 00       	mov    edx,0x90
  77b182:	be 00 00 00 00       	mov    esi,0x0
  77b187:	48 89 c7             	mov    rdi,rax
  77b18a:	e8 d9 00 cd ff       	call   44b268
  77b18f:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b196:	48 05 64 05 00 00    	add    rax,0x564
  77b19c:	ba 0a 00 00 00       	mov    edx,0xa
  77b1a1:	be 00 00 00 00       	mov    esi,0x0
  77b1a6:	48 89 c7             	mov    rdi,rax
  77b1a9:	e8 ba 00 cd ff       	call   44b268
  77b1ae:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  77b1b1:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b1b8:	89 d6                	mov    esi,edx
  77b1ba:	48 89 c7             	mov    rdi,rax
  77b1bd:	e8 7e 88 00 00       	call   783a40
  77b1c2:	83 bd a8 fe ff ff 00 	cmp    DWORD PTR [rbp-0x158],0x0
  77b1c9:	74 15                	je     77b1e0
  77b1cb:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b1d2:	8b 95 a8 fe ff ff    	mov    edx,DWORD PTR [rbp-0x158]
  77b1d8:	89 90 70 05 00 00    	mov    DWORD PTR [rax+0x570],edx
  77b1de:	eb 19                	jmp    77b1f9
  77b1e0:	bf ff ff ff ff       	mov    edi,0xffffffff
  77b1e5:	e8 dc 76 7e 00       	call   f628c6
  77b1ea:	89 c2                	mov    edx,eax
  77b1ec:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b1f3:	89 90 70 05 00 00    	mov    DWORD PTR [rax+0x570],edx
  77b1f9:	0f b6 85 18 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xe8]
  77b200:	84 c0                	test   al,al
  77b202:	74 22                	je     77b226
  77b204:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  77b20b:	48 83 c0 58          	add    rax,0x58
  77b20f:	48 89 c7             	mov    rdi,rax
  77b212:	e8 f4 b5 7d 00       	call   f5680b
  77b217:	48 8b 95 a0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x160]
  77b21e:	89 82 74 05 00 00    	mov    DWORD PTR [rdx+0x574],eax
  77b224:	eb 11                	jmp    77b237
  77b226:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b22d:	c7 80 74 05 00 00 00 	mov    DWORD PTR [rax+0x574],0x0
  77b234:	00 00 00
  77b237:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  77b23d:	83 f8 01             	cmp    eax,0x1
  77b240:	0f 84 02 06 00 00    	je     77b848
  77b246:	83 f8 02             	cmp    eax,0x2
  77b249:	0f 84 d5 07 00 00    	je     77ba24
  77b24f:	85 c0                	test   eax,eax
  77b251:	0f 85 6b 0e 00 00    	jne    77c0c2
  77b257:	8b 85 14 ff ff ff    	mov    eax,DWORD PTR [rbp-0xec]
  77b25d:	89 c2                	mov    edx,eax
  77b25f:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b266:	66 89 90 92 00 00 00 	mov    WORD PTR [rax+0x92],dx
  77b26d:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b274:	8b 80 78 05 00 00    	mov    eax,DWORD PTR [rax+0x578]
  77b27a:	83 f8 04             	cmp    eax,0x4
  77b27d:	74 12                	je     77b291
  77b27f:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b286:	8b 80 78 05 00 00    	mov    eax,DWORD PTR [rax+0x578]
  77b28c:	83 f8 05             	cmp    eax,0x5
  77b28f:	75 19                	jne    77b2aa
  77b291:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b298:	ba 01 00 00 00       	mov    edx,0x1
  77b29d:	be 04 00 00 00       	mov    esi,0x4
  77b2a2:	48 89 c7             	mov    rdi,rax
  77b2a5:	e8 3c 1c fd ff       	call   74cee6
  77b2aa:	83 bd b0 fe ff ff 6b 	cmp    DWORD PTR [rbp-0x150],0x6b
  77b2b1:	74 0d                	je     77b2c0
  77b2b3:	83 bd b0 fe ff ff 70 	cmp    DWORD PTR [rbp-0x150],0x70
  77b2ba:	0f 85 15 01 00 00    	jne    77b3d5
  77b2c0:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b2c7:	c7 40 70 00 00 00 00 	mov    DWORD PTR [rax+0x70],0x0
  77b2ce:	8b 95 74 ff ff ff    	mov    edx,DWORD PTR [rbp-0x8c]
  77b2d4:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b2db:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  77b2de:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  77b2e1:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b2e8:	89 90 a4 00 00 00    	mov    DWORD PTR [rax+0xa4],edx
  77b2ee:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b2f5:	8b 88 70 05 00 00    	mov    ecx,DWORD PTR [rax+0x570]
  77b2fb:	48 8b 95 a0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x160]
  77b302:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77b309:	89 ce                	mov    esi,ecx
  77b30b:	48 89 c7             	mov    rdi,rax
  77b30e:	e8 c7 16 00 00       	call   77c9da
  77b313:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b31a:	c7 80 78 05 00 00 00 	mov    DWORD PTR [rax+0x578],0x0
  77b321:	00 00 00
  77b324:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b32b:	66 c7 80 8a 00 00 00 	mov    WORD PTR [rax+0x8a],0x0
  77b332:	00 00
  77b334:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b33b:	66 c7 80 96 00 00 00 	mov    WORD PTR [rax+0x96],0x0
  77b342:	00 00
  77b344:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b34b:	66 c7 80 98 00 00 00 	mov    WORD PTR [rax+0x98],0x0
  77b352:	00 00
  77b354:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b35b:	66 c7 80 9a 00 00 00 	mov    WORD PTR [rax+0x9a],0x0
  77b362:	00 00
  77b364:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  77b367:	89 c2                	mov    edx,eax
  77b369:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b370:	66 89 90 8c 00 00 00 	mov    WORD PTR [rax+0x8c],dx
  77b377:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b37e:	66 c7 40 74 01 00    	mov    WORD PTR [rax+0x74],0x1
  77b384:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b38b:	66 c7 80 8e 00 00 00 	mov    WORD PTR [rax+0x8e],0x0
  77b392:	00 00
  77b394:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b39b:	66 c7 80 90 00 00 00 	mov    WORD PTR [rax+0x90],0xffff
  77b3a2:	ff ff
  77b3a4:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  77b3a7:	89 c2                	mov    edx,eax
  77b3a9:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b3b0:	66 89 90 9c 00 00 00 	mov    WORD PTR [rax+0x9c],dx
  77b3b7:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b3be:	ba 01 00 00 00       	mov    edx,0x1
  77b3c3:	be 01 00 00 00       	mov    esi,0x1
  77b3c8:	48 89 c7             	mov    rdi,rax
  77b3cb:	e8 16 1b fd ff       	call   74cee6
  77b3d0:	e9 6e 04 00 00       	jmp    77b843
  77b3d5:	83 bd b0 fe ff ff 70 	cmp    DWORD PTR [rbp-0x150],0x70
  77b3dc:	0f 8e 2c 01 00 00    	jle    77b50e
  77b3e2:	83 bd b0 fe ff ff 75 	cmp    DWORD PTR [rbp-0x150],0x75
  77b3e9:	0f 8f 1f 01 00 00    	jg     77b50e
  77b3ef:	8b 95 70 ff ff ff    	mov    edx,DWORD PTR [rbp-0x90]
  77b3f5:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b3fc:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  77b3ff:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  77b405:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b40c:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  77b412:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  77b418:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b41f:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  77b422:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  77b425:	89 c2                	mov    edx,eax
  77b427:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b42e:	66 89 90 8c 00 00 00 	mov    WORD PTR [rax+0x8c],dx
  77b435:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  77b438:	89 c2                	mov    edx,eax
  77b43a:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b441:	66 89 90 8e 00 00 00 	mov    WORD PTR [rax+0x8e],dx
  77b448:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  77b44b:	89 c2                	mov    edx,eax
  77b44d:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b454:	66 89 90 90 00 00 00 	mov    WORD PTR [rax+0x90],dx
  77b45b:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  77b45e:	89 c2                	mov    edx,eax
  77b460:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b467:	66 89 90 9c 00 00 00 	mov    WORD PTR [rax+0x9c],dx
  77b46e:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  77b474:	89 c2                	mov    edx,eax
  77b476:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b47d:	66 89 90 64 05 00 00 	mov    WORD PTR [rax+0x564],dx
  77b484:	8b 85 04 ff ff ff    	mov    eax,DWORD PTR [rbp-0xfc]
  77b48a:	89 c2                	mov    edx,eax
  77b48c:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b493:	66 89 90 66 05 00 00 	mov    WORD PTR [rax+0x566],dx
  77b49a:	8b 85 08 ff ff ff    	mov    eax,DWORD PTR [rbp-0xf8]
  77b4a0:	89 c2                	mov    edx,eax
  77b4a2:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b4a9:	66 89 90 6a 05 00 00 	mov    WORD PTR [rax+0x56a],dx
  77b4b0:	8b 85 0c ff ff ff    	mov    eax,DWORD PTR [rbp-0xf4]
  77b4b6:	89 c2                	mov    edx,eax
  77b4b8:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b4bf:	66 89 90 68 05 00 00 	mov    WORD PTR [rax+0x568],dx
  77b4c6:	8b 85 10 ff ff ff    	mov    eax,DWORD PTR [rbp-0xf0]
  77b4cc:	89 c2                	mov    edx,eax
  77b4ce:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b4d5:	66 89 90 6c 05 00 00 	mov    WORD PTR [rax+0x56c],dx
  77b4dc:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  77b4df:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b4e6:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  77b4e9:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b4f0:	66 c7 80 96 00 00 00 	mov    WORD PTR [rax+0x96],0x64
  77b4f7:	64 00
  77b4f9:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b500:	66 c7 80 8a 00 00 00 	mov    WORD PTR [rax+0x8a],0x64
  77b507:	64 00
  77b509:	e9 35 03 00 00       	jmp    77b843
  77b50e:	83 bd b0 fe ff ff 76 	cmp    DWORD PTR [rbp-0x150],0x76
  77b515:	0f 8e 91 00 00 00    	jle    77b5ac
  77b51b:	83 bd b0 fe ff ff 79 	cmp    DWORD PTR [rbp-0x150],0x79
  77b522:	0f 8f 84 00 00 00    	jg     77b5ac
  77b528:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  77b52e:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b535:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  77b53b:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  77b53e:	89 c2                	mov    edx,eax
  77b540:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b547:	66 89 90 8c 00 00 00 	mov    WORD PTR [rax+0x8c],dx
  77b54e:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  77b551:	89 c2                	mov    edx,eax
  77b553:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b55a:	66 89 90 8e 00 00 00 	mov    WORD PTR [rax+0x8e],dx
  77b561:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  77b564:	89 c2                	mov    edx,eax
  77b566:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b56d:	66 89 90 90 00 00 00 	mov    WORD PTR [rax+0x90],dx
  77b574:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  77b577:	89 c2                	mov    edx,eax
  77b579:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b580:	66 89 90 9c 00 00 00 	mov    WORD PTR [rax+0x9c],dx
  77b587:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b58e:	66 c7 80 96 00 00 00 	mov    WORD PTR [rax+0x96],0x64
  77b595:	64 00
  77b597:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b59e:	66 c7 80 8a 00 00 00 	mov    WORD PTR [rax+0x8a],0x64
  77b5a5:	64 00
  77b5a7:	e9 97 02 00 00       	jmp    77b843
  77b5ac:	83 bd b0 fe ff ff 7a 	cmp    DWORD PTR [rbp-0x150],0x7a
  77b5b3:	0f 85 b4 00 00 00    	jne    77b66d
  77b5b9:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  77b5bf:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b5c6:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  77b5c9:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
  77b5cc:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b5d3:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  77b5d9:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  77b5dc:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b5e3:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  77b5e9:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  77b5ec:	89 c2                	mov    edx,eax
  77b5ee:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b5f5:	66 89 90 88 00 00 00 	mov    WORD PTR [rax+0x88],dx
  77b5fc:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  77b5ff:	89 c2                	mov    edx,eax
  77b601:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b608:	66 89 90 8c 00 00 00 	mov    WORD PTR [rax+0x8c],dx
  77b60f:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  77b612:	89 c2                	mov    edx,eax
  77b614:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b61b:	66 89 90 8e 00 00 00 	mov    WORD PTR [rax+0x8e],dx
  77b622:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  77b625:	89 c2                	mov    edx,eax
  77b627:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b62e:	66 89 90 90 00 00 00 	mov    WORD PTR [rax+0x90],dx
  77b635:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  77b638:	89 c2                	mov    edx,eax
  77b63a:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b641:	66 89 90 9c 00 00 00 	mov    WORD PTR [rax+0x9c],dx
  77b648:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b64f:	66 c7 80 96 00 00 00 	mov    WORD PTR [rax+0x96],0x64
  77b656:	64 00
  77b658:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b65f:	66 c7 80 8a 00 00 00 	mov    WORD PTR [rax+0x8a],0x64
  77b666:	64 00
  77b668:	e9 55 0a 00 00       	jmp    77c0c2
  77b66d:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  77b670:	89 c2                	mov    edx,eax
  77b672:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b679:	66 89 90 8c 00 00 00 	mov    WORD PTR [rax+0x8c],dx
  77b680:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  77b683:	89 c2                	mov    edx,eax
  77b685:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b68c:	66 89 90 8e 00 00 00 	mov    WORD PTR [rax+0x8e],dx
  77b693:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  77b696:	89 c2                	mov    edx,eax
  77b698:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b69f:	66 89 90 90 00 00 00 	mov    WORD PTR [rax+0x90],dx
  77b6a6:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  77b6a9:	89 c2                	mov    edx,eax
  77b6ab:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b6b2:	66 89 90 84 00 00 00 	mov    WORD PTR [rax+0x84],dx
  77b6b9:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  77b6bc:	89 c2                	mov    edx,eax
  77b6be:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b6c5:	66 89 90 9c 00 00 00 	mov    WORD PTR [rax+0x9c],dx
  77b6cc:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b6d3:	8b 88 70 05 00 00    	mov    ecx,DWORD PTR [rax+0x570]
  77b6d9:	48 8b 95 a0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x160]
  77b6e0:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77b6e7:	89 ce                	mov    esi,ecx
  77b6e9:	48 89 c7             	mov    rdi,rax
  77b6ec:	e8 8d 0b 00 00       	call   77c27e
  77b6f1:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b6f8:	0f b7 90 8a 00 00 00 	movzx  edx,WORD PTR [rax+0x8a]
  77b6ff:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b706:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  77b70d:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b714:	ba 01 00 00 00       	mov    edx,0x1
  77b719:	be 01 00 00 00       	mov    esi,0x1
  77b71e:	48 89 c7             	mov    rdi,rax
  77b721:	e8 c0 17 fd ff       	call   74cee6
  77b726:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  77b72b:	75 70                	jne    77b79d
  77b72d:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  77b733:	89 c2                	mov    edx,eax
  77b735:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b73c:	66 89 90 64 05 00 00 	mov    WORD PTR [rax+0x564],dx
  77b743:	8b 85 04 ff ff ff    	mov    eax,DWORD PTR [rbp-0xfc]
  77b749:	89 c2                	mov    edx,eax
  77b74b:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b752:	66 89 90 66 05 00 00 	mov    WORD PTR [rax+0x566],dx
  77b759:	8b 85 08 ff ff ff    	mov    eax,DWORD PTR [rbp-0xf8]
  77b75f:	89 c2                	mov    edx,eax
  77b761:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b768:	66 89 90 6a 05 00 00 	mov    WORD PTR [rax+0x56a],dx
  77b76f:	8b 85 0c ff ff ff    	mov    eax,DWORD PTR [rbp-0xf4]
  77b775:	89 c2                	mov    edx,eax
  77b777:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b77e:	66 89 90 68 05 00 00 	mov    WORD PTR [rax+0x568],dx
  77b785:	8b 85 10 ff ff ff    	mov    eax,DWORD PTR [rbp-0xf0]
  77b78b:	89 c2                	mov    edx,eax
  77b78d:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b794:	66 89 90 6c 05 00 00 	mov    WORD PTR [rax+0x56c],dx
  77b79b:	eb 72                	jmp    77b80f
  77b79d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77b7a1:	8b 00                	mov    eax,DWORD PTR [rax]
  77b7a3:	89 c2                	mov    edx,eax
  77b7a5:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b7ac:	66 89 90 64 05 00 00 	mov    WORD PTR [rax+0x564],dx
  77b7b3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77b7b7:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  77b7ba:	89 c2                	mov    edx,eax
  77b7bc:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b7c3:	66 89 90 66 05 00 00 	mov    WORD PTR [rax+0x566],dx
  77b7ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77b7ce:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  77b7d1:	89 c2                	mov    edx,eax
  77b7d3:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b7da:	66 89 90 6a 05 00 00 	mov    WORD PTR [rax+0x56a],dx
  77b7e1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77b7e5:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  77b7e8:	89 c2                	mov    edx,eax
  77b7ea:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b7f1:	66 89 90 68 05 00 00 	mov    WORD PTR [rax+0x568],dx
  77b7f8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77b7fc:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  77b7ff:	89 c2                	mov    edx,eax
  77b801:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b808:	66 89 90 6c 05 00 00 	mov    WORD PTR [rax+0x56c],dx
  77b80f:	83 bd b0 fe ff ff 0e 	cmp    DWORD PTR [rbp-0x150],0xe
  77b816:	7f 19                	jg     77b831
  77b818:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  77b81e:	89 c2                	mov    edx,eax
  77b820:	83 e2 03             	and    edx,0x3
  77b823:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b82a:	66 89 90 94 00 00 00 	mov    WORD PTR [rax+0x94],dx
  77b831:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  77b834:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b83b:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  77b83e:	e9 7f 08 00 00       	jmp    77c0c2
  77b843:	e9 7a 08 00 00       	jmp    77c0c2
  77b848:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b84f:	ba 01 00 00 00       	mov    edx,0x1
  77b854:	be 01 00 00 00       	mov    esi,0x1
  77b859:	48 89 c7             	mov    rdi,rax
  77b85c:	e8 85 16 fd ff       	call   74cee6
  77b861:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  77b867:	89 c2                	mov    edx,eax
  77b869:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b870:	66 89 90 8a 00 00 00 	mov    WORD PTR [rax+0x8a],dx
  77b877:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b87e:	66 c7 80 96 00 00 00 	mov    WORD PTR [rax+0x96],0x1
  77b885:	01 00
  77b887:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b88e:	66 c7 80 fe 01 00 00 	mov    WORD PTR [rax+0x1fe],0x1
  77b895:	01 00
  77b897:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  77b89a:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b8a1:	89 90 04 02 00 00    	mov    DWORD PTR [rax+0x204],edx
  77b8a7:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  77b8ad:	89 c2                	mov    edx,eax
  77b8af:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b8b6:	66 89 90 0e 02 00 00 	mov    WORD PTR [rax+0x20e],dx
  77b8bd:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  77b8c3:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b8ca:	89 90 14 02 00 00    	mov    DWORD PTR [rax+0x214],edx
  77b8d0:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b8d7:	c6 80 0b 02 00 00 64 	mov    BYTE PTR [rax+0x20b],0x64
  77b8de:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77b8e4:	89 c2                	mov    edx,eax
  77b8e6:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b8ed:	66 89 90 10 02 00 00 	mov    WORD PTR [rax+0x210],dx
  77b8f4:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
  77b8f7:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b8fe:	89 90 18 02 00 00    	mov    DWORD PTR [rax+0x218],edx
  77b904:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b90b:	c6 80 0c 02 00 00 64 	mov    BYTE PTR [rax+0x20c],0x64
  77b912:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b919:	66 c7 80 22 02 00 00 	mov    WORD PTR [rax+0x222],0x1
  77b920:	01 00
  77b922:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  77b925:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b92c:	89 90 28 02 00 00    	mov    DWORD PTR [rax+0x228],edx
  77b932:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  77b935:	89 c2                	mov    edx,eax
  77b937:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b93e:	66 89 90 32 02 00 00 	mov    WORD PTR [rax+0x232],dx
  77b945:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  77b948:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b94f:	89 90 38 02 00 00    	mov    DWORD PTR [rax+0x238],edx
  77b955:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b95c:	c6 80 2f 02 00 00 64 	mov    BYTE PTR [rax+0x22f],0x64
  77b963:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  77b966:	89 c2                	mov    edx,eax
  77b968:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b96f:	66 89 90 34 02 00 00 	mov    WORD PTR [rax+0x234],dx
  77b976:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  77b979:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b980:	89 90 3c 02 00 00    	mov    DWORD PTR [rax+0x23c],edx
  77b986:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b98d:	c6 80 30 02 00 00 64 	mov    BYTE PTR [rax+0x230],0x64
  77b994:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  77b997:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b99e:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  77b9a1:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  77b9a4:	83 c0 01             	add    eax,0x1
  77b9a7:	89 c2                	mov    edx,eax
  77b9a9:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b9b0:	66 89 90 90 00 00 00 	mov    WORD PTR [rax+0x90],dx
  77b9b7:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  77b9ba:	89 c2                	mov    edx,eax
  77b9bc:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b9c3:	66 89 90 84 00 00 00 	mov    WORD PTR [rax+0x84],dx
  77b9ca:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b9d1:	0f b7 80 84 00 00 00 	movzx  eax,WORD PTR [rax+0x84]
  77b9d8:	66 85 c0             	test   ax,ax
  77b9db:	74 2f                	je     77ba0c
  77b9dd:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b9e4:	c6 80 21 02 00 00 01 	mov    BYTE PTR [rax+0x221],0x1
  77b9eb:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77b9f2:	0f b7 80 84 00 00 00 	movzx  eax,WORD PTR [rax+0x84]
  77b9f9:	66 85 c0             	test   ax,ax
  77b9fc:	7e 0e                	jle    77ba0c
  77b9fe:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77ba05:	c6 80 fd 01 00 00 01 	mov    BYTE PTR [rax+0x1fd],0x1
  77ba0c:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  77ba0f:	89 c2                	mov    edx,eax
  77ba11:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77ba18:	66 89 90 9c 00 00 00 	mov    WORD PTR [rax+0x9c],dx
  77ba1f:	e9 9e 06 00 00       	jmp    77c0c2
  77ba24:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77ba2b:	ba 01 00 00 00       	mov    edx,0x1
  77ba30:	be 01 00 00 00       	mov    esi,0x1
  77ba35:	48 89 c7             	mov    rdi,rax
  77ba38:	e8 a9 14 fd ff       	call   74cee6
  77ba3d:	83 bd b0 fe ff ff 10 	cmp    DWORD PTR [rbp-0x150],0x10
  77ba44:	74 1b                	je     77ba61
  77ba46:	83 bd b0 fe ff ff 12 	cmp    DWORD PTR [rbp-0x150],0x12
  77ba4d:	74 12                	je     77ba61
  77ba4f:	83 bd b0 fe ff ff 04 	cmp    DWORD PTR [rbp-0x150],0x4
  77ba56:	74 09                	je     77ba61
  77ba58:	83 bd b0 fe ff ff 14 	cmp    DWORD PTR [rbp-0x150],0x14
  77ba5f:	75 12                	jne    77ba73
  77ba61:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77ba68:	66 c7 80 8a 00 00 00 	mov    WORD PTR [rax+0x8a],0x1
  77ba6f:	01 00
  77ba71:	eb 16                	jmp    77ba89
  77ba73:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  77ba79:	89 c2                	mov    edx,eax
  77ba7b:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77ba82:	66 89 90 8a 00 00 00 	mov    WORD PTR [rax+0x8a],dx
  77ba89:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77ba90:	66 c7 80 96 00 00 00 	mov    WORD PTR [rax+0x96],0x1
  77ba97:	01 00
  77ba99:	83 bd b0 fe ff ff 04 	cmp    DWORD PTR [rbp-0x150],0x4
  77baa0:	0f 85 c0 01 00 00    	jne    77bc66
  77baa6:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  77baa9:	89 c2                	mov    edx,eax
  77baab:	c1 e2 0e             	shl    edx,0xe
  77baae:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bab5:	66 89 90 54 05 00 00 	mov    WORD PTR [rax+0x554],dx
  77babc:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  77bac2:	83 e8 01             	sub    eax,0x1
  77bac5:	89 c2                	mov    edx,eax
  77bac7:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bace:	66 89 90 94 00 00 00 	mov    WORD PTR [rax+0x94],dx
  77bad5:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77badb:	8d 50 ff             	lea    edx,[rax-0x1]
  77bade:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bae5:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  77bae8:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  77baeb:	85 c0                	test   eax,eax
  77baed:	0f 85 09 01 00 00    	jne    77bbfc
  77baf3:	bf 32 00 00 00       	mov    edi,0x32
  77baf8:	e8 03 8f d5 ff       	call   4d4a00
  77bafd:	85 c0                	test   eax,eax
  77baff:	0f 95 c0             	setne  al
  77bb02:	84 c0                	test   al,al
  77bb04:	0f 84 13 01 00 00    	je     77bc1d
  77bb0a:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bb11:	48 05 88 23 00 00    	add    rax,0x2388
  77bb17:	41 b8 00 00 00 00    	mov    r8d,0x0
  77bb1d:	b9 02 00 00 00       	mov    ecx,0x2
  77bb22:	ba ff ff ff ff       	mov    edx,0xffffffff
  77bb27:	be ff ff ff ff       	mov    esi,0xffffffff
  77bb2c:	48 89 c7             	mov    rdi,rax
  77bb2f:	e8 da bb fd ff       	call   75770e
  77bb34:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77bb37:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77bb3a:	89 c6                	mov    esi,eax
  77bb3c:	48 8b 05 85 29 71 01 	mov    rax,QWORD PTR [rip+0x1712985]        # 1e8e4c8
  77bb43:	48 8d b8 88 cd 12 00 	lea    rdi,[rax+0x12cd88]
  77bb4a:	e8 2b cf fd ff       	call   758a7a
  77bb4f:	85 c0                	test   eax,eax
  77bb51:	0f 95 c0             	setne  al
  77bb54:	84 c0                	test   al,al
  77bb56:	0f 84 c1 00 00 00    	je     77bc1d
  77bb5c:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bb63:	0f b7 90 54 05 00 00 	movzx  edx,WORD PTR [rax+0x554]
  77bb6a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77bb6d:	01 c2                	add    edx,eax
  77bb6f:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bb76:	66 89 90 54 05 00 00 	mov    WORD PTR [rax+0x554],dx
  77bb7d:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bb84:	48 8b 98 c8 40 00 00 	mov    rbx,QWORD PTR [rax+0x40c8]
  77bb8b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77bb8e:	89 c6                	mov    esi,eax
  77bb90:	48 8b 05 31 29 71 01 	mov    rax,QWORD PTR [rip+0x1712931]        # 1e8e4c8
  77bb97:	48 8d b8 88 cd 12 00 	lea    rdi,[rax+0x12cd88]
  77bb9e:	e8 57 ce fd ff       	call   7589fa
  77bba3:	48 98                	cdqe
  77bba5:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  77bba9:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  77bbac:	66 0f be d0          	movsx  dx,al
  77bbb0:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bbb7:	66 89 90 94 00 00 00 	mov    WORD PTR [rax+0x94],dx
  77bbbe:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bbc5:	48 8b 98 d0 40 00 00 	mov    rbx,QWORD PTR [rax+0x40d0]
  77bbcc:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77bbcf:	89 c6                	mov    esi,eax
  77bbd1:	48 8b 05 f0 28 71 01 	mov    rax,QWORD PTR [rip+0x17128f0]        # 1e8e4c8
  77bbd8:	48 8d b8 88 cd 12 00 	lea    rdi,[rax+0x12cd88]
  77bbdf:	e8 16 ce fd ff       	call   7589fa
  77bbe4:	48 98                	cdqe
  77bbe6:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  77bbea:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  77bbed:	0f be d0             	movsx  edx,al
  77bbf0:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bbf7:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  77bbfa:	eb 21                	jmp    77bc1d
  77bbfc:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bc03:	0f b7 90 54 05 00 00 	movzx  edx,WORD PTR [rax+0x554]
  77bc0a:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  77bc0d:	01 c2                	add    edx,eax
  77bc0f:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bc16:	66 89 90 54 05 00 00 	mov    WORD PTR [rax+0x554],dx
  77bc1d:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  77bc20:	89 c2                	mov    edx,eax
  77bc22:	c1 e2 0b             	shl    edx,0xb
  77bc25:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bc2c:	66 89 90 5a 05 00 00 	mov    WORD PTR [rax+0x55a],dx
  77bc33:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bc3a:	0f b7 90 5a 05 00 00 	movzx  edx,WORD PTR [rax+0x55a]
  77bc41:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bc48:	8b 80 70 05 00 00    	mov    eax,DWORD PTR [rax+0x570]
  77bc4e:	83 e0 1f             	and    eax,0x1f
  77bc51:	01 c2                	add    edx,eax
  77bc53:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bc5a:	66 89 90 5a 05 00 00 	mov    WORD PTR [rax+0x55a],dx
  77bc61:	e9 5c 04 00 00       	jmp    77c0c2
  77bc66:	83 bd b0 fe ff ff 06 	cmp    DWORD PTR [rbp-0x150],0x6
  77bc6d:	75 28                	jne    77bc97
  77bc6f:	8b 95 74 ff ff ff    	mov    edx,DWORD PTR [rbp-0x8c]
  77bc75:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bc7c:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  77bc7f:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  77bc82:	89 c2                	mov    edx,eax
  77bc84:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bc8b:	66 89 90 9c 00 00 00 	mov    WORD PTR [rax+0x9c],dx
  77bc92:	e9 2b 04 00 00       	jmp    77c0c2
  77bc97:	83 bd b0 fe ff ff 10 	cmp    DWORD PTR [rbp-0x150],0x10
  77bc9e:	0f 85 9d 01 00 00    	jne    77be41
  77bca4:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bcab:	48 05 88 38 00 00    	add    rax,0x3888
  77bcb1:	be 00 00 00 00       	mov    esi,0x0
  77bcb6:	48 89 c7             	mov    rdi,rax
  77bcb9:	e8 68 7d 00 00       	call   783a26
  77bcbe:	48 8b 95 a0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x160]
  77bcc5:	89 42 78             	mov    DWORD PTR [rdx+0x78],eax
  77bcc8:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bccf:	48 05 88 38 00 00    	add    rax,0x3888
  77bcd5:	be 01 00 00 00       	mov    esi,0x1
  77bcda:	48 89 c7             	mov    rdi,rax
  77bcdd:	e8 44 7d 00 00       	call   783a26
  77bce2:	48 8b 95 a0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x160]
  77bce9:	89 42 7c             	mov    DWORD PTR [rdx+0x7c],eax
  77bcec:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bcf3:	48 05 88 38 00 00    	add    rax,0x3888
  77bcf9:	be 02 00 00 00       	mov    esi,0x2
  77bcfe:	48 89 c7             	mov    rdi,rax
  77bd01:	e8 20 7d 00 00       	call   783a26
  77bd06:	89 c2                	mov    edx,eax
  77bd08:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bd0f:	66 89 90 84 00 00 00 	mov    WORD PTR [rax+0x84],dx
  77bd16:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bd1d:	48 05 88 38 00 00    	add    rax,0x3888
  77bd23:	be 03 00 00 00       	mov    esi,0x3
  77bd28:	48 89 c7             	mov    rdi,rax
  77bd2b:	e8 f6 7c 00 00       	call   783a26
  77bd30:	89 c2                	mov    edx,eax
  77bd32:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bd39:	66 89 90 88 00 00 00 	mov    WORD PTR [rax+0x88],dx
  77bd40:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bd47:	48 05 88 38 00 00    	add    rax,0x3888
  77bd4d:	be 04 00 00 00       	mov    esi,0x4
  77bd52:	48 89 c7             	mov    rdi,rax
  77bd55:	e8 cc 7c 00 00       	call   783a26
  77bd5a:	89 c2                	mov    edx,eax
  77bd5c:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bd63:	66 89 90 8c 00 00 00 	mov    WORD PTR [rax+0x8c],dx
  77bd6a:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bd71:	48 05 88 38 00 00    	add    rax,0x3888
  77bd77:	be 05 00 00 00       	mov    esi,0x5
  77bd7c:	48 89 c7             	mov    rdi,rax
  77bd7f:	e8 a2 7c 00 00       	call   783a26
  77bd84:	89 c2                	mov    edx,eax
  77bd86:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bd8d:	66 89 90 8e 00 00 00 	mov    WORD PTR [rax+0x8e],dx
  77bd94:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bd9b:	48 05 88 38 00 00    	add    rax,0x3888
  77bda1:	be 06 00 00 00       	mov    esi,0x6
  77bda6:	48 89 c7             	mov    rdi,rax
  77bda9:	e8 78 7c 00 00       	call   783a26
  77bdae:	89 c2                	mov    edx,eax
  77bdb0:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bdb7:	66 89 90 90 00 00 00 	mov    WORD PTR [rax+0x90],dx
  77bdbe:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bdc5:	48 05 88 38 00 00    	add    rax,0x3888
  77bdcb:	be 07 00 00 00       	mov    esi,0x7
  77bdd0:	48 89 c7             	mov    rdi,rax
  77bdd3:	e8 4e 7c 00 00       	call   783a26
  77bdd8:	89 c2                	mov    edx,eax
  77bdda:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bde1:	66 89 90 92 00 00 00 	mov    WORD PTR [rax+0x92],dx
  77bde8:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bdef:	48 05 88 38 00 00    	add    rax,0x3888
  77bdf5:	be 08 00 00 00       	mov    esi,0x8
  77bdfa:	48 89 c7             	mov    rdi,rax
  77bdfd:	e8 24 7c 00 00       	call   783a26
  77be02:	89 c2                	mov    edx,eax
  77be04:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77be0b:	66 89 90 94 00 00 00 	mov    WORD PTR [rax+0x94],dx
  77be12:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77be19:	48 05 88 38 00 00    	add    rax,0x3888
  77be1f:	be 09 00 00 00       	mov    esi,0x9
  77be24:	48 89 c7             	mov    rdi,rax
  77be27:	e8 fa 7b 00 00       	call   783a26
  77be2c:	89 c2                	mov    edx,eax
  77be2e:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77be35:	66 89 90 9c 00 00 00 	mov    WORD PTR [rax+0x9c],dx
  77be3c:	e9 81 02 00 00       	jmp    77c0c2
  77be41:	83 bd b0 fe ff ff 0b 	cmp    DWORD PTR [rbp-0x150],0xb
  77be48:	74 0d                	je     77be57
  77be4a:	83 bd b0 fe ff ff 0f 	cmp    DWORD PTR [rbp-0x150],0xf
  77be51:	0f 85 c2 00 00 00    	jne    77bf19
  77be57:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77be5e:	66 c7 80 fe 01 00 00 	mov    WORD PTR [rax+0x1fe],0x1
  77be65:	01 00
  77be67:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77be6e:	c7 80 04 02 00 00 ff 	mov    DWORD PTR [rax+0x204],0xffffffff
  77be75:	ff ff ff
  77be78:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  77be7e:	89 c2                	mov    edx,eax
  77be80:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77be87:	66 89 90 0e 02 00 00 	mov    WORD PTR [rax+0x20e],dx
  77be8e:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  77be94:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77be9b:	89 90 14 02 00 00    	mov    DWORD PTR [rax+0x214],edx
  77bea1:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bea8:	c6 80 0b 02 00 00 64 	mov    BYTE PTR [rax+0x20b],0x64
  77beaf:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77beb5:	89 c2                	mov    edx,eax
  77beb7:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bebe:	66 89 90 10 02 00 00 	mov    WORD PTR [rax+0x210],dx
  77bec5:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
  77bec8:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77becf:	89 90 18 02 00 00    	mov    DWORD PTR [rax+0x218],edx
  77bed5:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bedc:	c6 80 0c 02 00 00 64 	mov    BYTE PTR [rax+0x20c],0x64
  77bee3:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  77bee6:	89 c2                	mov    edx,eax
  77bee8:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77beef:	66 89 90 12 02 00 00 	mov    WORD PTR [rax+0x212],dx
  77bef6:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  77bef9:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bf00:	89 90 1c 02 00 00    	mov    DWORD PTR [rax+0x21c],edx
  77bf06:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bf0d:	c6 80 0d 02 00 00 64 	mov    BYTE PTR [rax+0x20d],0x64
  77bf14:	e9 a9 01 00 00       	jmp    77c0c2
  77bf19:	83 bd b0 fe ff ff 14 	cmp    DWORD PTR [rbp-0x150],0x14
  77bf20:	0f 85 c3 00 00 00    	jne    77bfe9
  77bf26:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bf2d:	48 05 54 05 00 00    	add    rax,0x554
  77bf33:	ba 06 00 00 00       	mov    edx,0x6
  77bf38:	be 00 00 00 00       	mov    esi,0x0
  77bf3d:	48 89 c7             	mov    rdi,rax
  77bf40:	e8 23 f3 cc ff       	call   44b268
  77bf45:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bf4c:	48 05 5a 05 00 00    	add    rax,0x55a
  77bf52:	ba 06 00 00 00       	mov    edx,0x6
  77bf57:	be 00 00 00 00       	mov    esi,0x0
  77bf5c:	48 89 c7             	mov    rdi,rax
  77bf5f:	e8 04 f3 cc ff       	call   44b268
  77bf64:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77bf6a:	89 c2                	mov    edx,eax
  77bf6c:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bf73:	66 89 90 84 00 00 00 	mov    WORD PTR [rax+0x84],dx
  77bf7a:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  77bf7d:	89 c2                	mov    edx,eax
  77bf7f:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bf86:	66 89 90 88 00 00 00 	mov    WORD PTR [rax+0x88],dx
  77bf8d:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  77bf93:	89 c2                	mov    edx,eax
  77bf95:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bf9c:	66 89 90 94 00 00 00 	mov    WORD PTR [rax+0x94],dx
  77bfa3:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bfaa:	c7 40 70 00 00 00 00 	mov    DWORD PTR [rax+0x70],0x0
  77bfb1:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bfb8:	c7 40 7c 64 00 00 00 	mov    DWORD PTR [rax+0x7c],0x64
  77bfbf:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77bfc6:	8b 88 70 05 00 00    	mov    ecx,DWORD PTR [rax+0x570]
  77bfcc:	48 8b 95 a0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x160]
  77bfd3:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77bfda:	89 ce                	mov    esi,ecx
  77bfdc:	48 89 c7             	mov    rdi,rax
  77bfdf:	e8 2a 01 00 00       	call   77c10e
  77bfe4:	e9 d9 00 00 00       	jmp    77c0c2
  77bfe9:	81 bd b0 fe ff ff 96 	cmp    DWORD PTR [rbp-0x150],0x96
  77bff0:	00 00 00
  77bff3:	0f 85 c9 00 00 00    	jne    77c0c2
  77bff9:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77c000:	66 c7 80 fe 01 00 00 	mov    WORD PTR [rax+0x1fe],0xffff
  77c007:	ff ff
  77c009:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77c010:	c7 80 04 02 00 00 ff 	mov    DWORD PTR [rax+0x204],0xffffffff
  77c017:	ff ff ff
  77c01a:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77c021:	66 c7 80 0e 02 00 00 	mov    WORD PTR [rax+0x20e],0xffff
  77c028:	ff ff
  77c02a:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  77c030:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77c037:	89 90 14 02 00 00    	mov    DWORD PTR [rax+0x214],edx
  77c03d:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77c043:	89 c2                	mov    edx,eax
  77c045:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77c04c:	66 89 90 10 02 00 00 	mov    WORD PTR [rax+0x210],dx
  77c053:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
  77c056:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77c05d:	89 90 18 02 00 00    	mov    DWORD PTR [rax+0x218],edx
  77c063:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
  77c066:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77c06c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  77c072:	b9 00 00 00 00       	mov    ecx,0x0
  77c077:	89 c6                	mov    esi,eax
  77c079:	48 8b 05 a0 18 71 01 	mov    rax,QWORD PTR [rip+0x17118a0]        # 1e8d920
  77c080:	48 89 c7             	mov    rdi,rax
  77c083:	e8 b8 40 f4 ff       	call   6c0140
  77c088:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  77c08c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  77c091:	74 2f                	je     77c0c2
  77c093:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  77c097:	48 8b 00             	mov    rax,QWORD PTR [rax]
  77c09a:	48 83 c0 18          	add    rax,0x18
  77c09e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  77c0a1:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
  77c0a4:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  77c0a8:	be 29 00 00 00       	mov    esi,0x29
  77c0ad:	48 89 cf             	mov    rdi,rcx
  77c0b0:	ff d0                	call   rax
  77c0b2:	89 c2                	mov    edx,eax
  77c0b4:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  77c0bb:	66 89 90 0e 02 00 00 	mov    WORD PTR [rax+0x20e],dx
  77c0c2:	48 81 c4 58 01 00 00 	add    rsp,0x158
  77c0c9:	5b                   	pop    rbx
  77c0ca:	c9                   	leave
  77c0cb:	c3                   	ret
