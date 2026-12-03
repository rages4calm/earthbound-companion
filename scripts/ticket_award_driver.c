/* Compiled ticket-award tails, private assets and isolated state.
 * Starts after payment/dialogue: does not claim full purchase-scene coverage. */
#include "game/display_text.c"
#include "game/inventory.h"
#include "platform/pc_options.h"
#include <stdio.h>
extern int eb_platform_main(int,char**);
#define CHECK(x) do{if(!(x)){fprintf(stderr,"FAIL %d: %s\n",__LINE__,#x);return 10;}}while(0)
int main(int argc,char**argv){
 char*boot[]={"fixture","--assets",argv[1],"--session-dir",argv[2],"--allow-redux-development","--headless","--frames","1","--inspect-shuffle"};CHECK(!eb_platform_main(10,boot));
 text_system_init();display_text_init();window_system_init();pc_options.instant_text=1;
 /* Ordinary flag reads still overwrite working memory with their boolean. */
 const uint8_t *real_blob=dialogue_blob;size_t real_size=dialogue_blob_size;
 for(int enabled=0;enabled<2;enabled++){
  uint8_t script[]={0x07,0x0D,0x03,0x02};
  dialogue_blob=script;dialogue_blob_size=sizeof(script);
  if(enabled)event_flag_set(781);else event_flag_clear(781);
  close_all_windows();create_window(WINDOW_TEXT_STANDARD);set_working_memory(2);
  ModeState check={0};dt_setup_init(&check,script,sizeof(script));
  mode_step_display_text(&check);CHECK(get_working_memory()==(unsigned)enabled);
 }
 /* The Keys-on path must keep normal flag semantics even when the false
  * target has the legacy award shape. No gift executes on this true branch. */
 {
  uint8_t script[]={0x07,0x0D,0x03,0x1B,0x02,0,0,0,0,0x02,0x1D,0x0E,0,178,0x02};
  uint32_t target=DIALOGUE_BLOB_BASE+10;
  for(int i=0;i<4;i++)script[5+i]=(uint8_t)(target>>(8*i));
  dialogue_blob=script;dialogue_blob_size=sizeof(script);event_flag_set(781);
  close_all_windows();create_window(WINDOW_TEXT_STANDARD);set_working_memory(2);
  ModeState check={0};dt_setup_init(&check,script,sizeof(script));
  mode_step_display_text(&check);CHECK(get_working_memory()==1);
 }
 dialogue_blob=real_blob;dialogue_blob_size=real_size;
 if(!maternalbound_enabled()){
  CHECK(is_key_item_type(178));memset(key_items_pool,0,sizeof(key_items_pool));
  key_items_give(178);CHECK(!restore_redux_regular_key_pool_items());CHECK(key_items_find(178)==178);
  puts("PASS: Original ordinary flag semantics and native ticket pool unchanged");return 0;
 }
 unsigned cases=0;
 const uint32_t vendors[]={0xC82945,0xC6DA6D};
 for(unsigned vendor=0;vendor<2;vendor++)for(int pool=0;pool<2;pool++)for(int recipient=1;recipient<=3;recipient++){
 game_state.party_count=game_state.player_controlled_party_count=3;
 memset(key_items_pool,0,sizeof(key_items_pool));
 for(int p=0;p<3;p++){game_state.party_members[p]=game_state.party_order[p]=p+1;memset(party_characters[p].items,0,ITEM_INVENTORY_SIZE);}
 /* A chosen recipient can be later in the party because earlier bags are full. */
 for(int p=0;p<recipient-1;p++)memset(party_characters[p].items,42,ITEM_INVENTORY_SIZE);
 party_ever_joined_mask=pool?7:0;game_state.money_carried=70;event_flag_clear(781);
 close_all_windows();create_window(WINDOW_TEXT_STANDARD);set_working_memory(0);set_argument_memory(0);
 TextBlock *block=NULL;const uint8_t *entry=resolve_text_addr(vendors[vendor],&block);CHECK(entry&&block);
 size_t size=block->size-(size_t)(entry-block->data);unsigned off=0;
 while(off+5<size&&off<1024&&memcmp(entry+off,(uint8_t[]){0x1B,0x01,0x07,0x0D,0x03},5))off++;
 CHECK(off<1024&&off+5<size);
 get_focus_window_info()->working_memory_storage=recipient;
 ModeState init={0};dt_setup_init(&init,entry+off,size-off);memset(&g_mode_stack,0,sizeof(g_mode_stack));mode_push(GAME_MODE_DISPLAY_TEXT,&init);
 for(unsigned tick=0;tick<10000&&g_mode_stack.depth;tick++){
  unsigned d=g_mode_stack.depth-1;unsigned mode=g_mode_stack.mode[d];
  if(mode==GAME_MODE_TEXT_PROMPT||mode==GAME_MODE_TEXT_DELAY){mode_pop(0);continue;}
  set_instant_printing();StepResult r=mode_dispatch_step(mode,&g_mode_stack.state[d]);if(r.kind==STEP_PUSH)mode_push(r.push_mode,r.push_init);else if(r.kind==STEP_POP)mode_pop(r.pop_result);
 }
 CHECK(!g_mode_stack.depth);CHECK(party_characters[recipient-1].items[0]==178);CHECK(!key_items_find(178));
 CHECK(game_state.money_carried==70);cases++;
 }
 printf("PASS: %u real ticket-award tails, both vendors, three recipients, before/after party migration; physical tickets stay in Goods; payment prefix not executed\n",cases);return 0;
}
