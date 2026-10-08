
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a227d <_ZN10KMissleSetD1Ev@@Base+0xcf8b>:
  6a227d:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  6a2284:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a2287:	48 83 c0 20          	add    rax,0x20
  6a228b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a228e:	48 8b 8d 38 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x1c8]
  6a2295:	8b 95 90 fd ff ff    	mov    edx,DWORD PTR [rbp-0x270]
  6a229b:	48 8b 9d 98 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x268]
  6a22a2:	be 03 00 00 00       	mov    esi,0x3
  6a22a7:	48 89 df             	mov    rdi,rbx
  6a22aa:	ff d0                	call   rax
  6a22ac:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  6a22af:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  6a22b3:	0f 8e 61 04 00 00    	jle    6a271a <_ZN10KMissleSetD1Ev@@Base+0xd428>
  6a22b9:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6a22bd:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a22c0:	83 f8 1b             	cmp    eax,0x1b
  6a22c3:	0f 84 14 03 00 00    	je     6a25dd <_ZN10KMissleSetD1Ev@@Base+0xd2eb>
  6a22c9:	48 8b 85 38 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c8]
  6a22d0:	48 05 c0 01 00 00    	add    rax,0x1c0
  6a22d6:	be 6e 01 00 00       	mov    esi,0x16e
  6a22db:	48 89 c7             	mov    rdi,rax
  6a22de:	e8 57 25 e3 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6a22e3:	85 c0                	test   eax,eax
  6a22e5:	0f 95 c0             	setne  al
  6a22e8:	84 c0                	test   al,al
  6a22ea:	0f 84 80 00 00 00    	je     6a2370 <_ZN10KMissleSetD1Ev@@Base+0xd07e>
  6a22f0:	48 8b 85 38 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c8]
  6a22f7:	48 05 c0 01 00 00    	add    rax,0x1c0
  6a22fd:	be 6e 01 00 00       	mov    esi,0x16e
  6a2302:	48 89 c7             	mov    rdi,rax
  6a2305:	e8 30 25 e3 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6a230a:	c1 e8 10             	shr    eax,0x10
  6a230d:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  6a2310:	48 8b 85 38 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c8]
  6a2317:	48 05 c0 01 00 00    	add    rax,0x1c0
  6a231d:	be 6e 01 00 00       	mov    esi,0x16e
  6a2322:	48 89 c7             	mov    rdi,rax
  6a2325:	e8 10 25 e3 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6a232a:	25 ff ff 00 00       	and    eax,0xffff
  6a232f:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  6a2332:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  6a2336:	74 0c                	je     6a2344 <_ZN10KMissleSetD1Ev@@Base+0xd052>
  6a2338:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6a233c:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a233f:	3b 45 b4             	cmp    eax,DWORD PTR [rbp-0x4c]
  6a2342:	75 2c                	jne    6a2370 <_ZN10KMissleSetD1Ev@@Base+0xd07e>
  6a2344:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  6a2348:	7e 26                	jle    6a2370 <_ZN10KMissleSetD1Ev@@Base+0xd07e>
  6a234a:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6a234d:	83 c0 64             	add    eax,0x64
  6a2350:	89 c1                	mov    ecx,eax
  6a2352:	0f af 4d ac          	imul   ecx,DWORD PTR [rbp-0x54]
  6a2356:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6a235b:	89 c8                	mov    eax,ecx
  6a235d:	f7 ea                	imul   edx
  6a235f:	c1 fa 05             	sar    edx,0x5
  6a2362:	89 c8                	mov    eax,ecx
  6a2364:	c1 f8 1f             	sar    eax,0x1f
  6a2367:	89 d1                	mov    ecx,edx
  6a2369:	29 c1                	sub    ecx,eax
  6a236b:	89 c8                	mov    eax,ecx
  6a236d:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
